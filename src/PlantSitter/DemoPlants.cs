namespace PlantSitter;

internal static class DemoPlants
{
    private static readonly CollectionPlantPreview Ficus = new("Фикус", "Гостиная · у окна",
        "Проверка сегодня", "plant_ficus.jpg", "Проверь верхний слой земли. Полей, если он сухой.", "3 декабря · Полито");
    private static readonly CollectionPlantPreview Sansevieria = new("Сансевиерия", "Спальня · на комоде",
        "Полито сегодня · проверка 14 декабря", "plant_sansevieria.jpg", "Проверь, просохла ли земля.", "10 декабря · Полито");
    private static readonly CollectionPlantPreview Spathiphyllum = new("Спатифиллум", "Кухня · на полке у окна",
        "Проверка сегодня", "plant_spathiphyllum.jpg", "Проверь верхний слой земли.");
    private static readonly CollectionPlantPreview Monstera = new("Монстера", "Гостиная · у балконной двери",
        "Проверка сегодня", "plant_monstera.jpg", "Проверь землю пальцем. Если верхний слой сухой, полей и слей воду из поддона.");
    private static readonly CollectionPlantPreview Violet = new("Фиалка", "Кухня · на подоконнике",
        "Проверка сегодня", "plant_violet.jpg", "Проверь землю под листьями. При поливе не мочи розетку, лей воду у края горшка.");
    private static readonly CollectionPlantPreview Orchid = new("Орхидея", "Спальня · на восточном окне",
        "Полито сегодня · проверка 21 декабря", "plant_orchid.jpg", "Посмотри на корни через горшок. Полей, если они стали серебристыми.", "10 декабря · Полито");
    private static readonly CollectionPlantPreview Fern = new("Папоротник", "Гостиная · на подставке",
        "Полито сегодня · проверка 18 декабря", "plant_fern.jpg", "Проверь влажность грунта. Если верхний слой подсох, равномерно полей землю.", "10 декабря · Полито");
    private static readonly CollectionPlantPreview Kalanchoe = new("Каланхоэ", "Кухня · рядом с фиалкой",
        "Проверка 21 декабря", "plant_kalanchoe.jpg", "Проверь, просохла ли земля. После полива слей лишнюю воду из поддона.");

    public static IReadOnlyList<CollectionPlantPreview> ToCheck { get; } = [Ficus, Monstera, Spathiphyllum, Violet];
    public static IReadOnlyList<CollectionPlantPreview> Watered { get; } = [Fern, Sansevieria, Orchid];
    public static IReadOnlyList<CollectionPlantPreview> Collection { get; } =
        [Ficus, Sansevieria, Spathiphyllum, Monstera, Violet, Orchid, Fern, Kalanchoe];
}

internal sealed record CollectionPlantPreview(
    string Name, string Location, string Status, string Photo, string CareInstructions, string? LastWatering = null);
