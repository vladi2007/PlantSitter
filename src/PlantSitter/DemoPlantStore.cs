using System.Text.Json;

namespace PlantSitter;

internal sealed class DemoPlantStore
{
    public static DemoPlantStore Current { get; } =
        new(Path.Combine(FileSystem.AppDataDirectory, "demo-plants.json"));

    private readonly string path;
    private readonly SemaphoreSlim fileLock = new(1, 1);

    internal DemoPlantStore(string path) => this.path = path;

    public async Task<PlantSnapshot> LoadAsync()
    {
        await fileLock.WaitAsync();
        try
        {
            return await LoadCoreAsync();
        }
        finally
        {
            fileLock.Release();
        }
    }

    public async Task AddPlantAsync(Plant plant)
    {
        await fileLock.WaitAsync();
        try
        {
            var snapshot = await LoadCoreAsync();
            await SaveCoreAsync(snapshot with { Plants = [.. snapshot.Plants, plant] });
        }
        finally
        {
            fileLock.Release();
        }
    }

    public Task EditPlantAsync(Plant editedPlant) =>
        UpdatePlantAsync(editedPlant.Id, (snapshot, index) =>
        {
            snapshot.Plants[index] = editedPlant with { Photo = snapshot.Plants[index].Photo };
            return snapshot;
        });

    public Task PostponeCheckAsync(string plantId, DateOnly today) =>
        UpdatePlantAsync(plantId, (snapshot, index) =>
        {
            var plant = snapshot.Plants[index];
            var tomorrow = today.AddDays(1);
            if (plant.NextCheck >= tomorrow)
                return snapshot;

            snapshot.Plants[index] = plant with { NextCheck = tomorrow };
            return snapshot;
        });

    public Task RecordWateringAsync(string plantId, DateOnly today) =>
        UpdatePlantAsync(plantId, (snapshot, index) =>
        {
            if (snapshot.Waterings.Any(record => record.PlantId == plantId && record.Date == today))
                return snapshot;

            var plant = snapshot.Plants[index];
            snapshot.Plants[index] = plant with { NextCheck = today.AddDays(plant.CheckIntervalDays) };
            return snapshot with { Waterings = [.. snapshot.Waterings, new WateringRecord(plantId, today)] };
        });

    public Task AddWateringNoteAsync(string plantId, DateOnly date, string note) =>
        UpdatePlantAsync(plantId, (snapshot, _) =>
        {
            int index = Array.FindIndex(snapshot.Waterings, record => record.PlantId == plantId && record.Date == date);
            if (index < 0)
                throw new InvalidOperationException("The watering record no longer exists.");

            snapshot.Waterings[index] = snapshot.Waterings[index] with { Note = note };
            return snapshot;
        });

    private async Task UpdatePlantAsync(string plantId, Func<PlantSnapshot, int, PlantSnapshot> update)
    {
        await fileLock.WaitAsync();
        try
        {
            var snapshot = await LoadCoreAsync();
            var index = Array.FindIndex(snapshot.Plants, plant => plant.Id == plantId);
            if (index < 0)
                throw new InvalidOperationException("The demo plant no longer exists.");

            await SaveCoreAsync(update(snapshot, index));
        }
        finally
        {
            fileLock.Release();
        }
    }

    private async Task<PlantSnapshot> LoadCoreAsync()
    {
        if (File.Exists(path))
        {
            PlantSnapshot stored;
            await using (var saved = File.OpenRead(path))
            {
                stored = await JsonSerializer.DeserializeAsync<PlantSnapshot>(saved)
                    ?? throw new JsonException("The demo plant file is empty.");
            }

            // Add the expanded mock history to existing demo installations.
            var missingHistory = DemoPlants.FicusHistory.Where(seed =>
                !stored.Waterings.Any(record => record.PlantId == seed.PlantId && record.Date == seed.Date)).ToArray();
            if (missingHistory.Length == 0)
                return stored;

            stored = stored with { Waterings = [.. stored.Waterings, .. missingHistory] };
            await SaveCoreAsync(stored);
            return stored;
        }

        var snapshot = DemoPlants.CreateSnapshot();
        await SaveCoreAsync(snapshot);
        return snapshot;
    }

    private async Task SaveCoreAsync(PlantSnapshot snapshot)
    {
        string temporaryPath = path + ".tmp";
        try
        {
            await using (var stream = File.Create(temporaryPath))
                await JsonSerializer.SerializeAsync(stream, snapshot);

            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}
