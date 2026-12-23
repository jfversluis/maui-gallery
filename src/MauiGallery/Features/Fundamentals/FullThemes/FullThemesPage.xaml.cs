using MauiGallery.DesignSystem.Components;
using MauiGallery.Features.Samples;
using Platform.Maui.Themes;

namespace MauiGallery.Features.Fundamentals;

public sealed partial class FullThemesPage : SamplePage
{
    /// <summary>
    /// The date and time pickers' row width below which they stack: each needs about 150 to show a full date (with its
    /// year) or a time with AM/PM in the widest themes; side by side at 320 wide, each got 93 and clipped.
    /// </summary>
    private const double DateTimeSideBySideWidth = 312;

    private Application? _application;
    private bool? _dateTimeSideBySide;

    public FullThemesPage(SamplePageServices services)
        : base(services)
    {
        InitializeComponent();
        var names = MauiThemes.All.Select(theme => theme.Name).ToArray();
        ApplyTheme.ItemsSource = names;
        ClassesTheme.ItemsSource = names;
        FieldsTheme.ItemsSource = names;
        ApplyTheme.SelectedIndex = IndexOf(MauiThemes.Material);
        ClassesTheme.SelectedIndex = IndexOf(MauiThemes.Fluent);
        FieldsTheme.SelectedIndex = IndexOf(MauiThemes.Cupertino);
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        DateTimeRow.SizeChanged += (_, _) => UpdateDateTimeLayout();
    }

    private void UpdateDateTimeLayout()
    {
        if (DateTimeRow.Width <= 0)
        {
            return;
        }

        var sideBySide = DateTimeRow.Width >= DateTimeSideBySideWidth;
        if (_dateTimeSideBySide == sideBySide)
        {
            return;
        }

        _dateTimeSideBySide = sideBySide;
        DateTimeRow.ColumnDefinitions.Clear();
        DateTimeRow.RowDefinitions.Clear();
        DateTimeRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        if (sideBySide)
        {
            DateTimeRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Grid.SetRow(FieldsTime, 0);
            Grid.SetColumn(FieldsTime, 1);
        }
        else
        {
            DateTimeRow.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            DateTimeRow.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetRow(FieldsTime, 1);
            Grid.SetColumn(FieldsTime, 0);
        }
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        _application = Application.Current;
        _application?.RequestedThemeChanged += OnRequestedThemeChanged;
        ShowThemes();
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        _application?.RequestedThemeChanged -= OnRequestedThemeChanged;
        _application = null;
    }

    // Each theme has light and dark colors: follow the gallery's theme.
    private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e) => ShowThemes();

    private void OnThemeChanged(object? sender, EventArgs e) => ShowThemes();

    private void ShowThemes()
    {
        Show(ApplyStage, ApplyTheme, ApplyExample, ApplyThemeSubstitution);
        Show(ClassesStage, ClassesTheme, ClassesExample, ClassesThemeSubstitution);
        Show(FieldsStage, FieldsTheme, FieldsExample, FieldsThemeSubstitution);
    }

    private static void Show(Border stage, Picker picker, ControlExample example, Substitution substitution)
    {
        if (picker.SelectedIndex < 0)
        {
            return;
        }

        var theme = MauiThemes.All[picker.SelectedIndex];
        var dark = Application.Current?.RequestedTheme == AppTheme.Dark;

        // The theme's implicit styles in the preview's own resources, so only the preview takes them. The old theme
        // comes out before the new one goes in: with two sets of styles merged at once, every view would restyle once
        // for each key of the new set.
        var merged = stage.Resources.MergedDictionaries;
        merged.Clear();
        merged.Add(ThemeStyles.Create(theme, dark));

        substitution.Value = $"MauiThemes.{PropertyName(theme)}";
        example.Output = $"{theme.Name} ({(dark ? "dark" : "light")}): {theme.Description}";
    }

    private static int IndexOf(MauiTheme theme) => MauiThemes.All.ToList().IndexOf(theme);

    private static string PropertyName(MauiTheme theme) => theme.Id switch
    {
        "cupertino" => nameof(MauiThemes.Cupertino),
        "material" => nameof(MauiThemes.Material),
        "fluent" => nameof(MauiThemes.Fluent),
        "adwaita" => nameof(MauiThemes.Adwaita),
        "macos" => nameof(MauiThemes.MacOS),
        _ => nameof(MauiThemes.HighContrast),
    };
}
