namespace PlantSitter;

public partial class AllPlantsPage : ContentPage
{
    public AllPlantsPage()
    {
        InitializeComponent();
        CollectionCount.Text = $"{DemoPlants.Collection.Count} растений";
        BindableLayout.SetItemsSource(PlantList, DemoPlants.Collection);
    }

    private async void OpenToday(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainTabs/Today/TodayPage");

    private async void OpenPlant(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is CollectionPlantPreview plant)
            await PlantDetailsPage.OpenAsync(plant);
    }
}
