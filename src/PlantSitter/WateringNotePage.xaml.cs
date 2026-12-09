using System.Globalization;

namespace PlantSitter;

public partial class WateringNotePage : ContentPage, IQueryAttributable
{
    internal const string RouteName = "watering-note";
    private const string PlantKey = "plant";
    private CollectionPlantPreview? currentPlant;

    public WateringNotePage() => InitializeComponent();

    internal static Task OpenAsync(CollectionPlantPreview plant) =>
        Shell.Current.GoToAsync(RouteName, new ShellNavigationQueryParameters { [PlantKey] = plant });

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(PlantKey, out var value) && value is CollectionPlantPreview plant)
        {
            currentPlant = plant;
            PlantAndDate.Text = $"{plant.Name} · {DemoPlants.Today.ToString("d MMMM", CultureInfo.GetCultureInfo("ru-RU"))}";
        }
    }

    private void UpdateSaveButton(object? sender, TextChangedEventArgs e)
    {
        if (SaveButton is not null)
            SaveButton.IsVisible = !string.IsNullOrWhiteSpace(e.NewTextValue);
    }

    private async void SaveNote(object? sender, EventArgs e)
    {
        if (currentPlant is not { } plant || Comment.Text?.Trim() is not { Length: > 0 } note
            || !SaveButton.IsEnabled)
            return;

        SaveButton.IsEnabled = SkipButton.IsEnabled = false;
        try
        {
            await DemoPlantStore.Current.AddWateringNoteAsync(plant.Id, DemoPlants.Today, note);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
            or System.Text.Json.JsonException or InvalidOperationException)
        {
            SaveButton.IsEnabled = SkipButton.IsEnabled = true;
            await DisplayAlertAsync("Заметку не удалось сохранить", "Попробуйте ещё раз.", "ОК");
            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void SkipNote(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
