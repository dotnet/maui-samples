namespace ChatClientWithTools.Controls;

// Three dots that pulse in turn while the assistant's reply is on its way.
public class TypingIndicator : HorizontalStackLayout
{
    const string AnimationName = "Typing";
    readonly BoxView[] _dots = new BoxView[3];

    public TypingIndicator()
    {
        Spacing = 5;
        HeightRequest = 22;
        SemanticProperties.SetDescription(this, "The assistant is typing");

        for (var i = 0; i < _dots.Length; i++)
        {
            var dot = new BoxView
            {
                WidthRequest = 8,
                HeightRequest = 8,
                CornerRadius = 4,
                Opacity = 0.4,
                VerticalOptions = LayoutOptions.Center
            };
            dot.SetAppThemeColor(BoxView.ColorProperty, AppResources.Color("PrimaryLight"), AppResources.Color("PrimaryDark"));
            _dots[i] = dot;
            Add(dot);
        }

        Loaded += (_, _) => StartAnimation();
        Unloaded += (_, _) => this.AbortAnimation(AnimationName);
    }

    void StartAnimation()
    {
        var animation = new Animation();
        for (var i = 0; i < _dots.Length; i++)
        {
            var dot = _dots[i];
            var start = i * 0.2;
            animation.Add(start, start + 0.3, new Animation(v => Pulse(dot, v), 0.4, 1));
            animation.Add(start + 0.3, start + 0.6, new Animation(v => Pulse(dot, v), 1, 0.4));
        }
        animation.Commit(this, AnimationName, length: 1200, repeat: () => true);
    }

    static void Pulse(BoxView dot, double value)
    {
        dot.Opacity = value;
        dot.TranslationY = (0.4 - value) * 5;
    }
}
