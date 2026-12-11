namespace PlantSitter;

public partial class AllPlantsPage : ContentPage
{
    public AllPlantsPage()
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

        var plants = snapshot.Collection(DemoPlants.Today);
        CollectionCount.Text = $"{plants.Length} растений";
        BindableLayout.SetItemsSource(PlantList, plants);
    }

    private async void OpenNewPlant(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(NewPlantPage.RouteName);

    private async void OpenToday(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainTabs/Today/TodayPage");

    private async void OpenPlant(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is CollectionPlantPreview plant)
            await PlantDetailsPage.OpenAsync(plant);
    }

    private async void OpenCalendar(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(CalendarPage.ShellRoute);
}
