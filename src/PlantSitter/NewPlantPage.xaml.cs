using System.Globalization;

namespace PlantSitter;

public partial class NewPlantPage : ContentPage
{
    internal const string RouteName = "new-plant";

    public NewPlantPage() => InitializeComponent();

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

        var plant = new Plant(Guid.NewGuid().ToString("N"), name, location, null, instructions,
            DateOnly.FromDateTime(date), interval);

        SaveButton.IsEnabled = false;
        try
        {
            await DemoPlantStore.Current.AddPlantAsync(plant);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            SaveButton.IsEnabled = true;
            await DisplayAlertAsync("Растение не удалось сохранить", "Введённые данные остались в форме. Попробуйте ещё раз.", "ОК");
            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void GoBack(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
