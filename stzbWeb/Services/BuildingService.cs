using stzbWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace stzbWeb.Services;

public class BuildingService
{
    private readonly GameDataService _gameDataService;
    private List<Building> _buildings = new();
    public event Action? OnBuildingsChanged;

    public BuildingService(GameDataService gameDataService)
    {
        _gameDataService = gameDataService;
    }

    public async Task InitializeAsync()
    {
        await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        try
        {
            var doc = await _gameDataService.GetGameDataAsync();
            var root = doc.RootElement;

            if (!root.TryGetProperty("Buildings", out var buildingsElement))
            {
                Console.WriteLine("错误：返回的 JSON 中缺少 'Buildings' 属性");
                return;
            }

            // 反序列化时要求属性名不区分大小写
            var loaded = JsonSerializer.Deserialize<List<Building>>(buildingsElement.GetRawText(), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (loaded != null)
            {
                _buildings = loaded;
                // 输出第一个建筑的 MaxLevel 以验证
                if (_buildings.Any())
                    Console.WriteLine($"第一个建筑 {_buildings[0].Name} MaxLevel = {_buildings[0].MaxLevel}");
                NotifyStateChanged();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"BuildingService.ReloadAsync 异常: {ex}");
        }
    }

    public List<Building> GetAllBuildings() => _buildings;

    public async Task<bool> UpgradeAsync(string id)
    {
        var newLevel = await _gameDataService.UpgradeBuildingAsync(id);
        if (newLevel.HasValue)
        {
            await ReloadAsync();
            return true;
        }
        return false;
    }

    public async Task<bool> MaxAllAsync()
    {
        var success = await _gameDataService.MaxAllBuildingsAsync();
        if (success)
        {
            await ReloadAsync();
            return true;
        }
        return false;
    }

    private void NotifyStateChanged() => OnBuildingsChanged?.Invoke();

    // 为了兼容之前的 Upgrade 方法调用（非异步），可以保留同步包装
    public void Upgrade(string id)
    {
        // 由于这是同步方法，不能直接 await，可以使用 Task.Run 或改为异步调用
        // 但建议在 UI 事件中直接调用 UpgradeAsync
        Task.Run(async () => await UpgradeAsync(id));
    }
}