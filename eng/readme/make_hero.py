#!/usr/bin/env python3
"""Compose a light/dark screenshot pair into one README hero image.

The light capture fills the left side and the dark capture the right side,
split along a diagonal. The result has rounded corners and a faint outline, so
it reads well on light and dark pages, on GitHub and in the Microsoft Learn
samples browser, without needing <picture>.

Usage:
    python3 eng/readme/make_hero.py images/foo-light.png images/foo-dark.png images/foo-hero.png

Requires Pillow (pip install pillow).
"""
import argparse
import re

from PIL import Image, ImageDraw

SUPERSAMPLE = 4


def parse_color(value):
    if not re.fullmatch(r"#?[0-9A-Fa-f]{6}", value):
        raise argparse.ArgumentTypeError(f"'{value}' isn't a color in #RRGGBB form.")
    value = value.lstrip("#")
    return tuple(int(value[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


def positive_int(value):
    number = int(value)
    if number <= 0:
        raise argparse.ArgumentTypeError(f"{value} must be greater than 0.")
    return number


def non_negative_int(value):
    number = int(value)
    if number < 0:
        raise argparse.ArgumentTypeError(f"{value} can't be negative.")
    return number


def fraction(value):
    number = float(value)
    if not 0 <= number <= 1:
        raise argparse.ArgumentTypeError(f"{value} must be between 0 and 1.")
    return number


def flatten(image, canvas):
    """Place a capture with a transparent background on a solid canvas."""
    background = Image.new("RGBA", image.size, canvas)
    background.alpha_composite(image)
    return background


def antialiased_mask(size, draw_shape):
    width, height = size
    big = Image.new("L", (width * SUPERSAMPLE, height * SUPERSAMPLE), 0)
    draw_shape(ImageDraw.Draw(big), SUPERSAMPLE)
    return big.resize(size, Image.LANCZOS)


def compose(light_path, dark_path, out_path, split, tilt, radius, max_width,
            light_canvas, dark_canvas, colors=256):
    light = Image.open(light_path).convert("RGBA")
    dark = Image.open(dark_path).convert("RGBA")
    if light.size != dark.size:
        raise SystemExit(f"Light {light.size} and dark {dark.size} captures must be the same size.")

    light = flatten(light, light_canvas)
    dark = flatten(dark, dark_canvas)
    width, height = light.size

    top_x = width * (split + tilt / 2)
    bottom_x = width * (split - tilt / 2)
    left_side = antialiased_mask(light.size, lambda d, s: d.polygon(
        [(0, 0), (top_x * s, 0), (bottom_x * s, height * s), (0, height * s)], fill=255))
    hero = Image.composite(light, dark, left_side)

    corner = antialiased_mask(hero.size, lambda d, s: d.rounded_rectangle(
        (0, 0, width * s - 1, height * s - 1), radius=radius * s, fill=255))
    hero.putalpha(corner)

    outline = Image.new("RGBA", hero.size, (0, 0, 0, 0))
    ImageDraw.Draw(outline).rounded_rectangle(
        (0, 0, width - 1, height - 1), radius=radius, outline=(128, 128, 128, 90), width=1)
    hero.alpha_composite(outline)

    if width > max_width:
        hero = hero.resize((max_width, round(height * max_width / width)), Image.LANCZOS)

    if colors:
        # A 256-color palette keeps screenshots visually identical at about a fifth of the file size.
        hero = hero.quantize(colors=colors, method=Image.Quantize.FASTOCTREE, dither=Image.Dither.FLOYDSTEINBERG)

    hero.save(out_path, optimize=True)
    print(f"{out_path}: {hero.size[0]}x{hero.size[1]}")


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("light")
    parser.add_argument("dark")
    parser.add_argument("output")
    parser.add_argument("--split", type=fraction, default=0.5,
                        help="Horizontal position of the split, as a fraction of the width (default 0.5).")
    parser.add_argument("--tilt", type=fraction, default=0.12,
                        help="How far the split leans, as a fraction of the width (default 0.12, 0 for vertical).")
    parser.add_argument("--radius", type=non_negative_int, default=28, help="Corner radius in pixels (default 28).")
    parser.add_argument("--max-width", type=positive_int, default=1600, help="Downscale wider images (default 1600).")
    parser.add_argument("--colors", type=non_negative_int, default=256,
                        help="Reduce the image to this many colors, up to 256, to keep it small (default 256, 0 for full color).")
    parser.add_argument("--light-canvas", type=parse_color, default="#E6E5EE",
                        help="Background behind transparent light captures (default #E6E5EE).")
    parser.add_argument("--dark-canvas", type=parse_color, default="#050507",
                        help="Background behind transparent dark captures (default #050507).")
    args = parser.parse_args()
    if args.colors > 256:
        parser.error("--colors can't be more than 256.")
    if not (0 <= args.split - args.tilt / 2 and args.split + args.tilt / 2 <= 1):
        parser.error("The split line must stay inside the image: keep --split minus and plus half of --tilt between 0 and 1.")
    compose(args.light, args.dark, args.output, args.split, args.tilt, args.radius,
            args.max_width, args.light_canvas, args.dark_canvas, args.colors)


if __name__ == "__main__":
    main()
