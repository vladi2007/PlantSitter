using System.Globalization;

namespace PlantSitter;

public partial class NewPlantPage : ContentPage, IQueryAttributable
{
    internal const string RouteName = "new-plant";

    private const string PlantKey = "edit-plant";
    private string? editPlantId;

    public NewPlantPage() => InitializeComponent();

    internal static Task OpenEditAsync(string plantId) =>
        Shell.Current.GoToAsync(RouteName, new ShellNavigationQueryParameters { [PlantKey] = plantId });

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(PlantKey, out var value) && value is string plantId)
            editPlantId = plantId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (editPlantId is not { } plantId)
            return;

        Title = FormHeading.Text = "Редактирование";
        SaveButton.IsEnabled = false;
        try
        {
            var snapshot = await DemoPlantStore.Current.LoadAsync();
            var plant = snapshot.Plants.FirstOrDefault(item => item.Id == plantId)
                ?? throw new InvalidOperationException("The demo plant no longer exists.");

            Name.Text = plant.Name;
            Location.Text = plant.Location;
            Instructions.Text = plant.CareInstructions;
            CheckDate.Date = plant.NextCheck.ToDateTime(TimeOnly.MinValue);
            Interval.Text = plant.CheckIntervalDays.ToString(CultureInfo.InvariantCulture);
            DatePlaceholder.IsVisible = false;
            SaveButton.IsEnabled = true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
            or System.Text.Json.JsonException or InvalidOperationException)
        {
            await DisplayAlertAsync("Растение не удалось загрузить", "Вернитесь в карточку и попробуйте ещё раз.", "ОК");
        }
    }

    private void UpdateDatePlaceholder(object? sender, DateChangedEventArgs e)
    {
        if (DatePlaceholder is not null)
            DatePlaceholder.IsVisible = CheckDate.Date is null;
    }

    private async void SavePlant(object? sender, EventArgs e)
    {
        if (!SaveButton.IsEnabled)
            return;

        string name = Name.Text?.Trim() ?? "";
        string location = Location.Text?.Trim() ?? "";
        string instructions = Instructions.Text?.Trim() ?? "";
        var checkDate = CheckDate.Date;
        bool validInterval = int.TryParse(Interval.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int interval)
            && interval > 0 && interval <= DateOnly.MaxValue.DayNumber - DemoPlants.Today.DayNumber;

        NameError.Text = name.Length == 0 ? "Укажите название." : "";
        LocationError.Text = location.Length == 0 ? "Укажите расположение." : "";
        InstructionsError.Text = instructions.Length == 0 ? "Добавьте инструкцию по уходу." : "";
        CheckDateError.Text = checkDate is null ? "Выберите дату проверки." : "";
        IntervalError.Text = !validInterval ? "Укажите положительный интервал в днях." : "";

        if (name.Length == 0 || location.Length == 0 || instructions.Length == 0
            || checkDate is not { } date || !validInterval)
            return;

        var plant = new Plant(editPlantId ?? Guid.NewGuid().ToString("N"), name, location, null, instructions,
            DateOnly.FromDateTime(date), interval);

        SaveButton.IsEnabled = false;
        try
        {
            if (editPlantId is null)
                await DemoPlantStore.Current.AddPlantAsync(plant);
            else
                await DemoPlantStore.Current.EditPlantAsync(plant);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidOperationException)
        {
            SaveButton.IsEnabled = true;
            await DisplayAlertAsync("Растение не удалось сохранить", "Введённые данные остались в форме. Попробуйте ещё раз.", "ОК");
            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void GoBack(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
