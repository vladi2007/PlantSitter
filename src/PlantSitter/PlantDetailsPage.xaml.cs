namespace PlantSitter;

public partial class PlantDetailsPage : ContentPage, IQueryAttributable
{
    internal const string RouteName = "plant-details";
    private const string PlantKey = "plant";
    private CollectionPlantPreview? currentPlant;
    private bool refreshAfterEdit;

    public PlantDetailsPage() => InitializeComponent();

    internal static Task OpenAsync(CollectionPlantPreview plant) =>
        Shell.Current.GoToAsync(RouteName, new ShellNavigationQueryParameters { [PlantKey] = plant });

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue(PlantKey, out var value) || value is not CollectionPlantPreview plant)
            return;

        ShowPlant(plant);
    }

    private void ShowPlant(CollectionPlantPreview plant)
    {
        currentPlant = plant;
        UpdateCareButtons(plant);
        Title = PlantName.Text = plant.Name;
        PlantPhoto.Source = plant.Photo;
        PlantLocation.Text = plant.Location;
        PlantStatus.Text = plant.Status;
        CareInstructions.Text = plant.CareInstructions;

        HistoryLink.Text = $"Все записи ({plant.WateringCount}) ›";
        LastWatering.Text = plant.LastWatering ?? "Пока нет записей";
        WateringNote.Text = plant.WateringNote;
        WateringNote.IsVisible = !string.IsNullOrEmpty(plant.WateringNote);
    }

    private void UpdateCareButtons(CollectionPlantPreview plant)
    {
        WaterButton.IsEnabled = !plant.WateredToday;
        PostponeButton.IsEnabled = plant.NeedsCheck && !plant.WateredToday;
    }

    private async void PostponeCheck(object? sender, EventArgs e)
    {
        if (PostponeButton.IsEnabled)
            await SaveCareActionAsync(DemoPlantStore.Current.PostponeCheckAsync, "Проверку не удалось перенести");
    }

    private async void RecordWatering(object? sender, EventArgs e)
    {
        if (WaterButton.IsEnabled)
            await SaveCareActionAsync(DemoPlantStore.Current.RecordWateringAsync, "Полив не удалось записать", openNote: true);
    }

    private async Task SaveCareActionAsync(Func<string, DateOnly, Task> save, string failureTitle, bool openNote = false)
    {
        if (currentPlant is not { } plant)
            return;

        WaterButton.IsEnabled = PostponeButton.IsEnabled = false;
        try
        {
            await save(plant.Id, DemoPlants.Today);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
            or System.Text.Json.JsonException or InvalidOperationException)
        {
            UpdateCareButtons(plant);
            await DisplayAlertAsync(failureTitle, "Попробуйте ещё раз.", "ОК");
            return;
        }

        await Shell.Current.GoToAsync("..");
        if (openNote)
            await WateringNotePage.OpenAsync(plant);
    }

    private async void OpenEdit(object? sender, EventArgs e)
    {
        if (currentPlant is { } plant)
        {
            refreshAfterEdit = true;
            await NewPlantPage.OpenEditAsync(plant.Id);
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!refreshAfterEdit || currentPlant is not { } plant)
            return;

        refreshAfterEdit = false;
        try
        {
            var snapshot = await DemoPlantStore.Current.LoadAsync();
            var updated = snapshot.Collection(DemoPlants.Today).FirstOrDefault(item => item.Id == plant.Id);
            if (updated is not null)
                ShowPlant(updated);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            await DisplayAlertAsync("Не удалось обновить карточку", "Попробуйте открыть карточку снова.", "ОК");
        }
    }

    private async void OpenHistory(object? sender, EventArgs e)
    {
        if (currentPlant is { } plant)
            await WateringHistoryPage.OpenAsync(plant);
    }

    private async void GoBack(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
