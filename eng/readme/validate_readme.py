#!/usr/bin/env python3
"""Check sample READMEs against eng/readme/sample-readme-guide.md.

Usage:
    python3 eng/readme/validate_readme.py [--check-links] README.md [README.md ...]

Errors make the script exit with code 1. Warnings are printed but don't fail.
--check-links also requests every external link and reports the ones that fail.
"""
import argparse
import os
import re
import sys
import urllib.error
import urllib.request

REQUIRED_FIELDS = ["name", "description", "page_type", "languages", "products", "urlFragment"]
VALID_PRODUCTS = {"dotnet", "dotnet-maui", "dotnet-aspire"}
HTML_TAGS = re.compile(r"<\s*(picture|img|source|video)\b", re.IGNORECASE)
IMAGE = re.compile(r"!\[([^\]]*)\]\(\s*<?([^)\s>]+)>?(?:\s+\"[^\"]*\")?\s*\)")
LINK = re.compile(r"(?<!!)\[[^\]]*\]\(\s*<?([^)\s>]+)>?(?:\s+\"[^\"]*\")?\s*\)")
OUTDATED = [
    (re.compile(r"follows? your GitHub theme", re.IGNORECASE), "mentions the GitHub theme, which Learn doesn't follow"),
    (re.compile(r"docs\.microsoft\.com"), "links to docs.microsoft.com instead of learn.microsoft.com"),
    (re.compile(r"learn\.microsoft\.com/[a-z]{2}-[a-z]{2}/"), "links to learn.microsoft.com with a locale"),
]


def split_front_matter(text):
    match = re.match(r"^\ufeff?---\r?\n(.*?)\r?\n---\r?\n", text, re.S)
    if not match:
        return None, text
    fields, current = {}, None
    for line in match.group(1).splitlines():
        if re.match(r"^[A-Za-z_]", line):
            key, _, value = line.partition(":")
            current = key.strip()
            fields[current] = value.strip().strip("\"'") if value.strip() else []
        elif line.strip().startswith("-") and isinstance(fields.get(current), list):
            fields[current].append(line.strip()[1:].strip())
    return fields, text[match.end():]


def without_code(body):
    body = re.sub(r"^\s*(```|~~~).*?^\s*\1", "", body, flags=re.S | re.M)
    return re.sub(r"`[^`\n]*`", "", body)


def check(path, link_cache, check_links):
    errors, warnings = [], []
    text = open(path, encoding="utf-8").read()
    folder = os.path.dirname(os.path.abspath(path))
    fields, body = split_front_matter(text)

    if fields is None:
        warnings.append("no front matter, so Learn doesn't publish this README")
    else:
        for field in REQUIRED_FIELDS:
            if not fields.get(field):
                errors.append(f"front matter is missing {field}")
        if fields.get("page_type") and fields["page_type"] != "sample":
            errors.append(f"page_type is {fields['page_type']}, not sample")
        for product in fields.get("products") or []:
            if product not in VALID_PRODUCTS:
                errors.append(f"products has {product}, which isn't a Learn product ID")
        fragment = fields.get("urlFragment") or ""
        if fragment and not re.fullmatch(r"[a-z0-9-]+", fragment):
            warnings.append(f"urlFragment {fragment} isn't lowercase letters, digits, and hyphens")
        if len(fields.get("description") or "") > 150:
            warnings.append(f"description is {len(fields['description'])} characters, more than 150")
        if fields.get("name") and not fields["name"].startswith(".NET MAUI - "):
            warnings.append("name doesn't start with '.NET MAUI - '")

    prose = without_code(body)
    if len(re.findall(r"^# ", prose, re.M)) != 1:
        errors.append("needs exactly one H1 heading")
    for match in HTML_TAGS.finditer(prose):
        errors.append(f"uses an HTML <{match.group(1).lower()}> tag, which Learn breaks")
    for pattern, message in OUTDATED:
        if pattern.search(prose):
            errors.append(message)

    for alt, target in IMAGE.findall(prose):
        if not alt.strip():
            errors.append(f"image {target} has no alt text")
        if not target.startswith(("http://", "https://")) and not os.path.isfile(os.path.join(folder, target)):
            errors.append(f"image {target} doesn't exist")

    for target in LINK.findall(prose):
        if target.startswith(("http://", "https://")):
            if check_links:
                status = link_cache.get(target)
                if status is None:
                    status = link_cache[target] = request(target)
                if status != 200:
                    errors.append(f"link {target} returned {status}")
        elif target.startswith(("#", "mailto:")):
            continue
        elif target.startswith("/"):
            errors.append(f"link {target} is root-relative, which breaks on GitHub")
        elif not os.path.exists(os.path.join(folder, target.split("#")[0])):
            errors.append(f"link {target} doesn't exist")
    return errors, warnings


def request(url):
    headers = {"User-Agent": "Mozilla/5.0 (maui-samples README check)"}
    for method in ("HEAD", "GET"):
        try:
            with urllib.request.urlopen(urllib.request.Request(url, method=method, headers=headers), timeout=20) as response:
                return response.status
        except urllib.error.HTTPError as error:
            # Some sites, such as nuget.org, reject HEAD requests, so retry with GET.
            if method == "GET":
                return error.code
        except Exception as error:  # noqa: BLE001 - report any network failure
            if method == "GET":
                return type(error).__name__
    return "unknown"


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--check-links", action="store_true", help="Request every external link.")
    parser.add_argument("readmes", nargs="+")
    args = parser.parse_args()
    failed, link_cache = False, {}
    for path in args.readmes:
        errors, warnings = check(path, link_cache, args.check_links)
        for message in errors:
            print(f"{path}: error: {message}")
        for message in warnings:
            print(f"{path}: warning: {message}")
        failed = failed or bool(errors)
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
