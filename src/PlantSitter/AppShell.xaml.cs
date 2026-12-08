namespace PlantSitter;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(PlantDetailsPage.RouteName, typeof(PlantDetailsPage));
	}
}
