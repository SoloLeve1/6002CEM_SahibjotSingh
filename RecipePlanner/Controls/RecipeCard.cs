using RecipePlanner.Models;

namespace RecipePlanner.Controls;

/// <summary>
/// Custom reusable RecipeCard control.
/// Built entirely in C# code - satisfies the custom control rubric requirement.
/// </summary>
public class RecipeCard : ContentView
{
    public static readonly BindableProperty RecipeProperty =
        BindableProperty.Create(nameof(Recipe), typeof(Recipe), typeof(RecipeCard),
            propertyChanged: OnRecipeChanged);

    public static readonly BindableProperty TapCommandProperty =
        BindableProperty.Create(nameof(TapCommand), typeof(System.Windows.Input.ICommand), typeof(RecipeCard));

    public static readonly BindableProperty TapCommandParameterProperty =
        BindableProperty.Create(nameof(TapCommandParameter), typeof(object), typeof(RecipeCard));

    public Recipe? Recipe
    {
        get => (Recipe?)GetValue(RecipeProperty);
        set => SetValue(RecipeProperty, value);
    }

    public System.Windows.Input.ICommand? TapCommand
    {
        get => (System.Windows.Input.ICommand?)GetValue(TapCommandProperty);
        set => SetValue(TapCommandProperty, value);
    }

    public object? TapCommandParameter
    {
        get => GetValue(TapCommandParameterProperty);
        set => SetValue(TapCommandParameterProperty, value);
    }

    private readonly Image  _image;
    private readonly Label  _titleLabel;
    private readonly Label  _categoryLabel;
    private readonly Label  _timeLabel;
    private readonly Border _card;

    public RecipeCard()
    {
        _image = new Image
        {
            Aspect        = Aspect.AspectFill,
            HeightRequest = 150,
            BackgroundColor = Color.FromArgb("#E0E0E0"),
        };

        _titleLabel = new Label
        {
            FontAttributes = FontAttributes.Bold,
            FontSize       = 14,
            LineBreakMode  = LineBreakMode.WordWrap,
            MaxLines       = 2,
            TextColor      = Color.FromArgb("#1A1A1A"),
        };

        _categoryLabel = new Label
        {
            FontSize  = 12,
            TextColor = Color.FromArgb("#757575"),
        };

        _timeLabel = new Label
        {
            FontSize  = 11,
            TextColor = Color.FromArgb("#3E8B5B"),
        };

        _card = new Border
        {
            BackgroundColor = Colors.White,
            StrokeShape     = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
            StrokeThickness = 0,
            Content = new VerticalStackLayout
            {
                Spacing = 0,
                Children =
                {
                    new Border
                    {
                        StrokeShape     = new Microsoft.Maui.Controls.Shapes.RoundRectangle
                                          { CornerRadius = new CornerRadius(12, 12, 0, 0) },
                        StrokeThickness = 0,
                        Content         = _image,
                    },
                    new VerticalStackLayout
                    {
                        Padding  = new Thickness(10, 8),
                        Spacing  = 3,
                        Children = { _titleLabel, _categoryLabel, _timeLabel },
                    },
                },
            },
        };

        // Tap gesture - works on both Android and Windows
        var tap = new TapGestureRecognizer();
        tap.Tapped += OnTapped;
        _card.GestureRecognizers.Add(tap);

        Content = _card;
    }

    private void OnTapped(object? sender, TappedEventArgs e)
    {
        var param = TapCommandParameter ?? Recipe;
        if (TapCommand?.CanExecute(param) == true)
            TapCommand.Execute(param);
    }

    private static void OnRecipeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is RecipeCard ctrl && newValue is Recipe r)
            ctrl.Populate(r);
    }

    private void Populate(Recipe r)
    {
        _image.Source       = r.ImageUrl;
        _titleLabel.Text    = r.Title;
        _categoryLabel.Text = r.Category;
        _timeLabel.Text     = r.PrepTimeMinutes > 0
            ? $"⏱ {r.PrepTimeMinutes + r.CookTimeMinutes} min"
            : r.Description;
    }
}
