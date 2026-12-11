using Microsoft.Maui.Controls.Shapes;

namespace PlantSitter;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();
        PlantSnapshot snapshot;
        try
        {
            snapshot = await DemoPlantStore.Current.LoadAsync();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            snapshot = DemoPlants.CreateSnapshot();
        }

        ToCheckSection.Children.Clear();
        WateredSection.Children.Clear();
        PopulateSection(ToCheckSection, "Нужно проверить", snapshot.ToCheck(DemoPlants.Today), "›");
        PopulateSection(WateredSection, "Уже полито сегодня", snapshot.Watered(DemoPlants.Today), "✓");
    }

    private Color Ink => (Color)Resources["PlantInk"];
    private Color Muted => (Color)Resources["PlantMuted"];
    private Color Green => (Color)Resources["PlantGreen"];

    private void PopulateSection(VerticalStackLayout section, string title, IReadOnlyList<CollectionPlantPreview> plants, string marker)
    {
        var heading = new Label
        {
            Text = title,
            TextColor = Ink,
            FontSize = 20,
            FontAttributes = FontAttributes.Bold
        };
        SemanticProperties.SetHeadingLevel(heading, SemanticHeadingLevel.Level2);

        var header = new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new(GridLength.Star), new(GridLength.Auto)
            },
            Padding = new Thickness(0, 0, 14, 2)
        };
        header.Add(heading);
        header.Add(new Label
        {
            Text = plants.Count.ToString(),
            TextColor = Muted,
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            VerticalOptions = LayoutOptions.Center
        }, 1);

        section.Add(header);
        foreach (var plant in plants)
            section.Add(CreatePlantRow(plant, marker));
    }

    private Border CreatePlantRow(CollectionPlantPreview plant, string marker)
    {
        var row = new Grid
        {
            Padding = new Thickness(10, 8),
            ColumnSpacing = 14,
            MinimumHeightRequest = 64,
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new(48), new(GridLength.Star), new(22)
            }
        };
        row.Add(new Border
        {
            HeightRequest = 48,
            BackgroundColor = (Color)Resources["PlantPale"],
            VerticalOptions = LayoutOptions.Center,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 9 },
            Content = new Image { Source = plant.Photo, Aspect = Aspect.AspectFill }
        });
        row.Add(new VerticalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            Spacing = 5,
            Children =
            {
                new Label { Text = plant.Name, TextColor = Ink, FontSize = 16, FontAttributes = FontAttributes.Bold },
                new Label { Text = plant.Location, TextColor = Muted, FontSize = 13 }
            }
        }, 1);
        row.Add(new Label
        {
            Text = marker,
            TextColor = Green,
            FontSize = 18,
            FontAttributes = FontAttributes.Bold,
            VerticalTextAlignment = TextAlignment.Center
        }, 2);

        var card = new Border
        {
            BackgroundColor = Colors.White,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 16 },
            Content = row
        };
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await PlantDetailsPage.OpenAsync(plant);
        card.GestureRecognizers.Add(tap);
        return card;
    }

    private async void OpenCollection(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainTabs/Collection/CollectionPage");

    private async void OpenCalendar(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(CalendarPage.ShellRoute);
}
