namespace PlantSitter;

public partial class AllPlantsPage : ContentPage
{
    private static readonly CollectionPlantPreview[] Plants =
    [
        new("Фикус", "Гостиная · у окна", "Проверка сегодня", "plant_ficus.jpg"),
        new("Сансевиерия", "Спальня · на комоде", "Полито сегодня · проверка 14 декабря", "plant_sansevieria.jpg"),
        new("Спатифиллум", "Кухня · на полке у окна", "Проверка сегодня", "plant_spathiphyllum.jpg"),
        new("Монстера", "Гостиная · у балконной двери", "Проверка сегодня", "plant_monstera.jpg"),
        new("Фиалка", "Кухня · на подоконнике", "Проверка сегодня", "plant_violet.jpg"),
        new("Орхидея", "Спальня · на восточном окне", "Полито сегодня · проверка 21 декабря", "plant_orchid.jpg"),
        new("Папоротник", "Гостиная · на подставке", "Полито сегодня · проверка 18 декабря", "plant_fern.jpg"),
        new("Каланхоэ", "Кухня · рядом с фиалкой", "Проверка 21 декабря", "plant_kalanchoe.jpg")
    ];

    public AllPlantsPage()
    {
        InitializeComponent();
        CollectionCount.Text = $"{Plants.Length} растений";
        BindableLayout.SetItemsSource(PlantList, Plants);
    }

    private async void OpenToday(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainTabs/Today/TodayPage");
}

internal sealed record CollectionPlantPreview(string Name, string Location, string Status, string Photo);
