namespace PlantSitter;

public partial class PlantDetailsPage : ContentPage, IQueryAttributable
{
    internal const string RouteName = "plant-details";
    private const string PlantKey = "plant";

    public PlantDetailsPage() => InitializeComponent();

    internal static Task OpenAsync(CollectionPlantPreview plant) =>
        Shell.Current.GoToAsync(RouteName, new ShellNavigationQueryParameters { [PlantKey] = plant });

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue(PlantKey, out var value) || value is not CollectionPlantPreview plant)
            return;

        Title = PlantName.Text = plant.Name;
        PlantPhoto.Source = plant.Photo;
        PlantLocation.Text = plant.Location;
        PlantStatus.Text = plant.Status;
        CareInstructions.Text = plant.CareInstructions;

        bool isFicus = plant.Photo == "plant_ficus.jpg";
        HistoryLink.Text = isFicus ? "Все записи (24) ›" : "";
        HistoryLink.IsVisible = isFicus;
        LastWatering.Text = plant.LastWatering ?? "Пока нет записей";
        WateringNote.Text = isFicus ? "У окна земля сохла медленно. В следующий раз проверить грунт глубже." : "";
        WateringNote.IsVisible = isFicus;
        EditButton.IsVisible = isFicus;
    }

    private async void GoBack(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
