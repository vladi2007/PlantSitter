namespace PlantSitter;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(PlantDetailsPage.RouteName, typeof(PlantDetailsPage));
		Routing.RegisterRoute(WateringNotePage.RouteName, typeof(WateringNotePage));
		Routing.RegisterRoute(WateringHistoryPage.RouteName, typeof(WateringHistoryPage));
		Routing.RegisterRoute(NewPlantPage.RouteName, typeof(NewPlantPage));
	}
}
