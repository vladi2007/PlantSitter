using Microsoft.Maui.Controls.Shapes;

namespace PlantSitter;

public partial class CalendarPage : ContentPage
{
    internal const string ShellRoute = "//MainTabs/Calendar/CalendarPage";

    private static readonly Color Ink = Color.FromArgb("#182C23");
    private static readonly Color Muted = Color.FromArgb("#52665B");
    private static readonly Color Green = Color.FromArgb("#245B43");
    private static readonly Color Pale = Color.FromArgb("#E3EDE3");
    private static readonly string[] Weekdays = ["Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс"];

    private readonly DateOnly monthStart = new(DemoPlants.Today.Year, DemoPlants.Today.Month, 1);
    private DateOnly selectedDate = DemoPlants.Today;
    private PlantSnapshot? snapshot;

    public CalendarPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        PlantSnapshot newest;
        try
        {
            newest = await DemoPlantStore.Current.LoadAsync();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            newest = DemoPlants.CreateSnapshot();
        }

        if (snapshot is not null && snapshot.Plants.SequenceEqual(newest.Plants)
            && snapshot.Waterings.SequenceEqual(newest.Waterings))
            return;

        double scrollY = CalendarScroll.ScrollY;
        snapshot = newest;
        RenderCalendar(newest);
        await CalendarScroll.ScrollToAsync(0, scrollY, false);
    }

    private void RenderCalendar(PlantSnapshot data)
    {
        MonthGrid.Children.Clear();
        for (int column = 0; column < Weekdays.Length; column++)
        {
            MonthGrid.Add(new Label
            {
                Text = Weekdays[column], FontSize = 12, TextColor = Muted, HorizontalTextAlignment = TextAlignment.Center
            }, column, 0);
        }

        var counts = data.Plants.GroupBy(plant => plant.NextCheck).ToDictionary(group => group.Key, group => group.Count());
        int offset = ((int)monthStart.DayOfWeek + 6) % 7;
        int days = DateTime.DaysInMonth(monthStart.Year, monthStart.Month);
        for (int day = 1; day <= days; day++)
        {
            var date = monthStart.AddDays(day - 1);
            int position = day - 1 + offset;
            MonthGrid.Add(CreateDayButton(data, date, counts.GetValueOrDefault(date)), position % 7, position / 7 + 1);
        }

        RenderChecks(data);
    }

    private Button CreateDayButton(PlantSnapshot data, DateOnly date, int count)
    {
        var selected = date == selectedDate;
        var day = new Button
        {
            Text = count == 0 ? date.Day.ToString() : $"{date.Day}\n• {count}",
            BackgroundColor = selected ? Green : count > 0 ? Pale : Colors.Transparent,
            TextColor = selected ? Colors.White : count > 0 ? Green : Ink,
            FontSize = 13,
            FontAttributes = selected || count > 0 ? FontAttributes.Bold : FontAttributes.None,
            BorderWidth = 0,
            Padding = 0,
            MinimumWidthRequest = 0,
            MinimumHeightRequest = 40,
            CornerRadius = 9
        };

        SemanticProperties.SetDescription(day, count == 0
            ? PlantSnapshot.FormatDate(date)
            : $"{PlantSnapshot.FormatDate(date)}, проверок: {count}");
        day.Clicked += (_, _) =>
        {
            if (selectedDate == date)
                return;
            selectedDate = date;
            RenderCalendar(data);
        };
        return day;
    }

    private void RenderChecks(PlantSnapshot data)
    {
        SelectedHeading.Text = PlantSnapshot.FormatDate(selectedDate);
        SelectedChecks.Children.Clear();
        var groups = data.CalendarChecks(selectedDate, DemoPlants.Today).GroupBy(plant => Room(plant.Location));

        foreach (var group in groups)
        {
            SelectedChecks.Add(new Label { Text = group.Key, FontSize = 14, TextColor = Muted, FontAttributes = FontAttributes.Bold });
            foreach (var plant in group)
                SelectedChecks.Add(CreatePlantCard(plant));
        }

        if (SelectedChecks.Children.Count == 0)
            SelectedChecks.Add(new Label { Text = "На эту дату проверок нет", FontSize = 15, TextColor = Muted });
    }

    private static string Room(string location) => location.Split('·', 2, StringSplitOptions.TrimEntries)[0];

    private static Border CreatePlantCard(CollectionPlantPreview plant)
    {
        var row = new Grid { ColumnDefinitions = new ColumnDefinitionCollection { new(48), new(GridLength.Star), new(16) }, ColumnSpacing = 14 };
        row.Add(new Border
        {
            StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 9 },
            HeightRequest = 48, BackgroundColor = Pale,
            Content = new Image { Source = plant.Photo, Aspect = Aspect.AspectFill }
        });
        row.Add(new VerticalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            Spacing = 4,
            Children =
            {
                new Label { Text = plant.Name, FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = Ink },
                new Label { Text = plant.Location, FontSize = 13, TextColor = Muted }
            }
        }, 1);
        row.Add(new Label { Text = "›", FontSize = 18, TextColor = Green, VerticalOptions = LayoutOptions.Center }, 2);

        var card = new Border
        {
            Padding = new Thickness(10, 8), BackgroundColor = Colors.White,
            StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 14 }, Content = row
        };
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await PlantDetailsPage.OpenAsync(plant);
        card.GestureRecognizers.Add(tap);
        return card;
    }

    private async void OpenToday(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainTabs/Today/TodayPage");

    private async void OpenCollection(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainTabs/Collection/CollectionPage");
}
