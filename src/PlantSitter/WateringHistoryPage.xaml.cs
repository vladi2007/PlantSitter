namespace PlantSitter;

public partial class WateringHistoryPage : ContentPage, IQueryAttributable
{
    internal const string RouteName = "watering-history";
    private const string PlantKey = "plant";
    private CollectionPlantPreview? currentPlant;

    public WateringHistoryPage() => InitializeComponent();

    internal static Task OpenAsync(CollectionPlantPreview plant) =>
        Shell.Current.GoToAsync(RouteName, new ShellNavigationQueryParameters { [PlantKey] = plant });

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(PlantKey, out var value) && value is CollectionPlantPreview plant)
            currentPlant = plant;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (currentPlant is not { } plant)
            return;

        PlantSummary.Text = plant.Name;
        try
        {
            var snapshot = await DemoPlantStore.Current.LoadAsync();
            var items = snapshot.Waterings
                .Where(record => record.PlantId == plant.Id)
                .OrderByDescending(record => record.Date)
                .Select(record => new WateringHistoryItem($"{PlantSnapshot.FormatDate(record.Date)} · Полито", record.Note))
                .ToArray();

            EmptyMessage.Text = "Пока нет записей о поливе";
            PlantSummary.Text = $"{plant.Name} · {items.Length} {RecordWord(items.Length)}";
            HistoryList.ItemsSource = items;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            EmptyMessage.Text = "Не удалось загрузить историю поливов";
            HistoryList.ItemsSource = Array.Empty<WateringHistoryItem>();
        }
    }

    private static string RecordWord(int count)
    {
        if (count % 100 is >= 11 and <= 14)
            return "записей";

        return (count % 10) switch
        {
            1 => "запись",
            2 or 3 or 4 => "записи",
            _ => "записей"
        };
    }

    private async void GoBack(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}

internal sealed record WateringHistoryItem(string Heading, string? Note)
{
    public bool HasNote => !string.IsNullOrWhiteSpace(Note);
}
