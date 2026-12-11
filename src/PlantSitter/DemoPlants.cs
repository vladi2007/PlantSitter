using System.Globalization;

namespace PlantSitter;

internal static class DemoPlants
{
    // Keep the mock date fixed so screenshots reproduce the Figma scenario.
    public static DateOnly Today { get; } = new(2026, 12, 10);

    public static IReadOnlyList<WateringRecord> FicusHistory { get; } =
    [
        new("ficus", Today.AddDays(-7), "У окна земля сохла медленно. В следующий раз проверить грунт глубже."),
        new("ficus", Today.AddDays(-14), "Переставил горшок с подоконника на подставку рядом с балконной дверью. Сверху земля казалась сухой, но у дальней стенки горшка ещё оставалась влажной. Поливал медленно, в два приёма. Через десять минут проверил поддон и слил остаток воды. В следующий раз сначала проверить грунт со стороны окна и посмотреть, не скручивается ли молодой лист."),
        new("ficus", Today.AddDays(-21), "Поддон проверил вечером."),
        new("ficus", Today.AddDays(-28)),
        new("ficus", Today.AddDays(-35), "Убрал сухой лист."),
        new("ficus", Today.AddDays(-42), "Проверил землю у стенки горшка."),
        new("ficus", Today.AddDays(-49)),
        new("ficus", Today.AddDays(-56)),
        new("ficus", Today.AddDays(-63), "Поддон проверил вечером."),
        new("ficus", Today.AddDays(-70)),
        new("ficus", Today.AddDays(-77), "Убрал сухой лист."),
        new("ficus", Today.AddDays(-84), "Проверил землю у стенки горшка."),
        new("ficus", Today.AddDays(-91)),
        new("ficus", Today.AddDays(-98)),
        new("ficus", Today.AddDays(-105), "Поддон проверил вечером."),
        new("ficus", Today.AddDays(-112)),
        new("ficus", Today.AddDays(-119), "Убрал сухой лист."),
        new("ficus", Today.AddDays(-126), "Проверил землю у стенки горшка."),
        new("ficus", Today.AddDays(-133)),
        new("ficus", Today.AddDays(-140)),
        new("ficus", Today.AddDays(-147), "Поддон проверил вечером."),
        new("ficus", Today.AddDays(-154)),
        new("ficus", Today.AddDays(-161), "Убрал сухой лист."),
        new("ficus", Today.AddDays(-168), "Проверил землю у стенки горшка."),
    ];

    public static PlantSnapshot CreateSnapshot() => new(
    [
        new("ficus", "Фикус", "Гостиная · у окна", "plant_ficus.jpg",
            "Проверь верхний слой земли. Полей, если он сухой.", Today, 7),
        new("sansevieria", "Сансевиерия", "Спальня · на комоде", "plant_sansevieria.jpg",
            "Проверь, просохла ли земля.", Today.AddDays(4), 4),
        new("spathiphyllum", "Спатифиллум", "Кухня · на полке у окна", "plant_spathiphyllum.jpg",
            "Проверь верхний слой земли.", Today, 7),
        new("monstera", "Монстера", "Гостиная · у балконной двери", "plant_monstera.jpg",
            "Проверь землю пальцем. Если верхний слой сухой, полей и слей воду из поддона.", Today, 7),
        new("violet", "Фиалка", "Кухня · на подоконнике", "plant_violet.jpg",
            "Проверь землю под листьями. При поливе не мочи розетку, лей воду у края горшка.", Today, 7),
        new("orchid", "Орхидея", "Спальня · на восточном окне", "plant_orchid.jpg",
            "Посмотри на корни через горшок. Полей, если они стали серебристыми.", Today.AddDays(11), 11),
        new("fern", "Папоротник", "Гостиная · на подставке", "plant_fern.jpg",
            "Проверь влажность грунта. Если верхний слой подсох, равномерно полей землю.", Today.AddDays(8), 8),
        new("kalanchoe", "Каланхоэ", "Кухня · рядом с фиалкой", "plant_kalanchoe.jpg",
            "Проверь, просохла ли земля. После полива слей лишнюю воду из поддона.", Today.AddDays(11), 11)
    ],
    [
        .. FicusHistory,
        new("sansevieria", Today),
        new("orchid", Today),
        new("fern", Today)
    ]);
}

internal sealed record Plant(string Id, string Name, string Location, string? Photo,
    string CareInstructions, DateOnly NextCheck, int CheckIntervalDays);

internal sealed record WateringRecord(string PlantId, DateOnly Date, string? Note = null);

internal sealed record PlantSnapshot(Plant[] Plants, WateringRecord[] Waterings)
{
    public CollectionPlantPreview[] Collection(DateOnly today) =>
        Plants.Select(plant => CreatePreview(plant, today)).ToArray();

    public CollectionPlantPreview[] ToCheck(DateOnly today) =>
        Plants.Where(plant => plant.NextCheck <= today && !WasWatered(plant.Id, today))
            .OrderBy(plant => plant.Id switch { "ficus" => 0, "monstera" => 1, "spathiphyllum" => 2, "violet" => 3, _ => 4 })
            .Select(plant => CreatePreview(plant, today)).ToArray();

    public CollectionPlantPreview[] Watered(DateOnly today) =>
        Plants.Where(plant => WasWatered(plant.Id, today))
            .OrderBy(plant => plant.Id switch { "fern" => 0, "sansevieria" => 1, "orchid" => 2, _ => 3 })
            .Select(plant => CreatePreview(plant, today)).ToArray();

    public IEnumerable<CollectionPlantPreview> CalendarChecks(DateOnly selected, DateOnly today) =>
        Plants.Where(plant => plant.NextCheck == selected).Select(plant => CreatePreview(plant, today));

    private bool WasWatered(string plantId, DateOnly date) =>
        Waterings.Any(record => record.PlantId == plantId && record.Date == date);

    private CollectionPlantPreview CreatePreview(Plant plant, DateOnly today)
    {
        var lastWatering = Waterings.Where(record => record.PlantId == plant.Id)
            .MaxBy(record => record.Date);
        var status = plant.NextCheck <= today ? "Проверка сегодня" : $"Проверка {FormatDate(plant.NextCheck)}";

        bool wateredToday = WasWatered(plant.Id, today);
        if (wateredToday)
            status = $"Полито сегодня · проверка {FormatDate(plant.NextCheck)}";

        return new(plant.Id, plant.Name, plant.Location, status, plant.Photo, plant.CareInstructions,
            lastWatering is null ? null : $"{FormatDate(lastWatering.Date)} · Полито", lastWatering?.Note, wateredToday, plant.NextCheck <= today,
            Waterings.Count(record => record.PlantId == plant.Id));
    }

    internal static string FormatDate(DateOnly date) =>
        date.ToString("d MMMM", CultureInfo.GetCultureInfo("ru-RU"));
}

internal sealed record CollectionPlantPreview(
    string Id, string Name, string Location, string Status, string? Photo, string CareInstructions,
    string? LastWatering, string? WateringNote, bool WateredToday, bool NeedsCheck, int WateringCount);
