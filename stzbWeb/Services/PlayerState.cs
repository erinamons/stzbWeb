using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace stzbWeb.Services;

public class PlayerState
{
    private readonly GameDataService _gameDataService;
    private readonly BuildingService _buildingService;

    public PlayerState(GameDataService gameDataService, BuildingService buildingService)
    {
        _gameDataService = gameDataService;
        _buildingService = buildingService;
        _buildingService.OnBuildingsChanged += async () => await ReloadAsync();
    }

    public string PlayerName { get; set; } = "率土之滨";
    public string UserId { get; set; } = "10086";
    public int Power { get; set; } = 1250;
    public int Territory { get; set; } = 8;

    private int _wood;
    private int _iron;
    private int _stone;
    private int _food;
    private int _jade;
    private int _coin;
    private int _resourceCapacity;

    public int Wood
    {
        get => _wood;
        set => SetField(ref _wood, value);
    }
    public int Iron
    {
        get => _iron;
        set => SetField(ref _iron, value);
    }
    public int Stone
    {
        get => _stone;
        set => SetField(ref _stone, value);
    }
    public int Food
    {
        get => _food;
        set => SetField(ref _food, value);
    }
    public int Jade
    {
        get => _jade;
        set => SetField(ref _jade, value);
    }
    public int Coin
    {
        get => _coin;
        set => SetField(ref _coin, value);
    }
    public int ResourceCapacity
    {
        get => _resourceCapacity;
        set => SetField(ref _resourceCapacity, value);
    }

    public event Action OnChange;

    private void SetField<T>(ref T field, T value)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            NotifyStateChanged();
        }
    }

    private void NotifyStateChanged() => OnChange?.Invoke();

    public async Task InitializeAsync()
    {
        await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        try
        {
            Console.WriteLine("PlayerState.ReloadAsync 开始");
            var doc = await _gameDataService.GetGameDataAsync();
            var root = doc.RootElement;

            if (!root.TryGetProperty("Resources", out var resources))
            {
                Console.WriteLine("错误：返回的 JSON 中缺少 'Resources' 属性");
                return;
            }

            int oldCapacity = ResourceCapacity;
            ResourceCapacity = resources.TryGetProperty("ResourceCapacity", out var cap) ? cap.GetInt32() : 5000;
            Console.WriteLine($"ResourceCapacity 从 {oldCapacity} 更新为 {ResourceCapacity}");

            Wood = resources.TryGetProperty("Wood", out var wood) ? wood.GetInt32() : 5000;
            Iron = resources.TryGetProperty("Iron", out var iron) ? iron.GetInt32() : 5000;
            Stone = resources.TryGetProperty("Stone", out var stone) ? stone.GetInt32() : 5000;
            Food = resources.TryGetProperty("Food", out var food) ? food.GetInt32() : 5000;
            Jade = resources.TryGetProperty("Jade", out var jade) ? jade.GetInt32() : 168;
            Coin = resources.TryGetProperty("Coin", out var coin) ? coin.GetInt32() : 5240;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ReloadAsync 异常: {ex}");
        }
    }

    private async Task<ResourceUpdateResult> UpdateResourceAsync(string key, int newValue)
    {
        var updates = new Dictionary<string, int> { { key, newValue } };
        var result = await _gameDataService.UpdateResourcesAsync(updates);
        if (result.Success && result.Details.TryGetValue(key, out var detail))
        {
            switch (key)
            {
                case "Wood": Wood = detail.NewValue; break;
                case "Iron": Iron = detail.NewValue; break;
                case "Stone": Stone = detail.NewValue; break;
                case "Food": Food = detail.NewValue; break;
                case "Jade": Jade = detail.NewValue; break;
                case "Coin": Coin = detail.NewValue; break;
            }
        }
        return result;
    }

    public async Task<ResourceUpdateResult> AddWoodAsync(int amount) => await UpdateResourceAsync("Wood", Wood + amount);
    public async Task<ResourceUpdateResult> AddIronAsync(int amount) => await UpdateResourceAsync("Iron", Iron + amount);
    public async Task<ResourceUpdateResult> AddStoneAsync(int amount) => await UpdateResourceAsync("Stone", Stone + amount);
    public async Task<ResourceUpdateResult> AddFoodAsync(int amount) => await UpdateResourceAsync("Food", Food + amount);
    public async Task<ResourceUpdateResult> AddJadeAsync(int amount) => await UpdateResourceAsync("Jade", Jade + amount);
    public async Task<ResourceUpdateResult> AddCoinAsync(int amount) => await UpdateResourceAsync("Coin", Coin + amount);

    public async Task<ResourceUpdateResult> SetWoodAsync(int value) => await UpdateResourceAsync("Wood", value);
    public async Task<ResourceUpdateResult> SetIronAsync(int value) => await UpdateResourceAsync("Iron", value);
    public async Task<ResourceUpdateResult> SetStoneAsync(int value) => await UpdateResourceAsync("Stone", value);
    public async Task<ResourceUpdateResult> SetFoodAsync(int value) => await UpdateResourceAsync("Food", value);
    public async Task<ResourceUpdateResult> SetJadeAsync(int value) => await UpdateResourceAsync("Jade", value);
    public async Task<ResourceUpdateResult> SetCoinAsync(int value) => await UpdateResourceAsync("Coin", value);

    public async Task<ResourceUpdateResult> AddAllResourcesAsync(int amount)
    {
        var updates = new Dictionary<string, int>
        {
            { "Wood", Wood + amount },
            { "Iron", Iron + amount },
            { "Stone", Stone + amount },
            { "Food", Food + amount }
        };
        var result = await _gameDataService.UpdateResourcesAsync(updates);
        if (result.Success)
        {
            if (result.Details.TryGetValue("Wood", out var w)) Wood = w.NewValue;
            if (result.Details.TryGetValue("Iron", out var i)) Iron = i.NewValue;
            if (result.Details.TryGetValue("Stone", out var s)) Stone = s.NewValue;
            if (result.Details.TryGetValue("Food", out var f)) Food = f.NewValue;
        }
        return result;
    }

    public void SetPlayerName(string newName)
    {
        PlayerName = newName;
        NotifyStateChanged();
    }
}