using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace stzbWeb.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameDataController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private readonly string _dataFilePath;

    public GameDataController(IWebHostEnvironment env)
    {
        _env = env;
        _dataFilePath = Path.Combine(_env.ContentRootPath, "App_Data", "game_data.json");
    }

    private void EnsureDirectoryExists()
    {
        var dir = Path.GetDirectoryName(_dataFilePath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir!);
    }

    private async Task<JsonDocument> ReadDataAsync()
    {
        EnsureDirectoryExists();
        if (!System.IO.File.Exists(_dataFilePath))
        {
            // 创建默认数据
            var defaultData = new
            {
                Resources = new
                {
                    Wood = 5000,
                    Iron = 5000,
                    Stone = 5000,
                    Food = 5000,
                    Jade = 168,
                    Coin = 5240,
                    ResourceCapacity = 5000
                },
                Buildings = new[]
                {
                    new { Id = "maincity", Name = "主城", Level = 1, MaxLevel = 8 },
                    new { Id = "school", Name = "校场", Level = 0, MaxLevel = 5 },
                    new { Id = "house", Name = "民居", Level = 0, MaxLevel = 20 },
                    new { Id = "warehouse", Name = "仓库", Level = 0, MaxLevel = 20 },
                    new { Id = "woodcamp", Name = "伐木场", Level = 0, MaxLevel = 20 },
                    new { Id = "ironcamp", Name = "炼铁场", Level = 0, MaxLevel = 20 },
                    new { Id = "mill", Name = "磨坊", Level = 0, MaxLevel = 20 },
                    new { Id = "stonecamp", Name = "采石场", Level = 0, MaxLevel = 20 },
                    new { Id = "vanguard", Name = "前锋营", Level = 0, MaxLevel = 5 },
                    new { Id = "recruit", Name = "募兵所", Level = 0, MaxLevel = 5 },
                    new { Id = "market", Name = "集市", Level = 0, MaxLevel = 5 },
                    new { Id = "barracks", Name = "兵营", Level = 0, MaxLevel = 20 }
                }
            };
            var json = JsonSerializer.Serialize(defaultData, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(_dataFilePath, json);
        }
        using var stream = System.IO.File.OpenRead(_dataFilePath);
        return await JsonDocument.ParseAsync(stream);
    }

    private async Task WriteDataAsync(object data)
    {
        EnsureDirectoryExists();
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await System.IO.File.WriteAllTextAsync(_dataFilePath, json);
    }

    // 计算资源上限（基础5000 + 仓库额外）
    private int CalculateResourceCapacity(List<Dictionary<string, object>> buildings)
    {
        const int baseCapacity = 5000;

        // 查找仓库建筑，兼容 JsonElement 和 string
        var warehouse = buildings.FirstOrDefault(b =>
        {
            if (b.TryGetValue("Id", out var idObj))
            {
                if (idObj is JsonElement idElem)
                    return idElem.GetString() == "warehouse";
                if (idObj is string idStr)
                    return idStr == "warehouse";
            }
            return false;
        });

        if (warehouse == null)
        {
            Console.WriteLine("[容量计算] 未找到仓库，返回基础容量 5000");
            return baseCapacity;
        }

        // 获取仓库等级，兼容 JsonElement 和 int
        int warehouseLevel = 0;
        if (warehouse.TryGetValue("Level", out var levelObj))
        {
            if (levelObj is JsonElement levelElem)
                warehouseLevel = levelElem.GetInt32();
            else if (levelObj is int levelInt)
                warehouseLevel = levelInt;
        }
        Console.WriteLine($"[容量计算] 仓库等级: {warehouseLevel}");

        if (warehouseLevel == 0)
        {
            Console.WriteLine("[容量计算] 仓库等级为0，返回基础容量 5000");
            return baseCapacity;
        }

        // 计算额外容量
        int extra = 0;
        for (int i = 1; i <= warehouseLevel; i++)
        {
            if (i == 1) extra += 10000;
            else if (i <= 15) extra += 30000;
            else if (i <= 18) extra += 70000;
            else extra += 80000;
        }
        int total = baseCapacity + extra;
        if (total > 1_000_000) total = 1_000_000; // 硬上限100万（但仓库满级只有80万+5000=805000）

        Console.WriteLine($"[容量计算] 额外: {extra}, 总容量: {total}");
        return total;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var doc = await ReadDataAsync();
            // 强制浏览器不缓存
            Response.Headers.Append("Cache-Control", "no-cache, no-store, must-revalidate");
            Response.Headers.Append("Pragma", "no-cache");
            Response.Headers.Append("Expires", "0");
            return Ok(doc.RootElement);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("resources")]
    public async Task<IActionResult> UpdateResources([FromBody] Dictionary<string, int> updates)
    {
        try
        {
            var doc = await ReadDataAsync();
            var root = doc.RootElement.Clone();

            var data = JsonSerializer.Deserialize<Dictionary<string, object>>(root.GetRawText());
            var resources = JsonSerializer.Deserialize<Dictionary<string, int>>(data["Resources"].ToString());
            var buildings = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(data["Buildings"].ToString());

            int capacity = CalculateResourceCapacity(buildings);
            Console.WriteLine($"[资源更新] 当前容量: {capacity}");

            var result = new ResourceUpdateResult { Success = true };
            var messages = new List<string>();

            foreach (var kv in updates)
            {
                if (!resources.ContainsKey(kv.Key)) continue;

                int oldValue = resources[kv.Key];
                int target = kv.Value; // 用户希望达到的目标值
                int increment = target - oldValue; // 用户希望增加的量

                Console.WriteLine($"[资源更新] 资源: {kv.Key}, 旧值: {oldValue}, 目标: {target}, 增量: {increment}");

                int newValue;
                int added;
                int overflow = 0;

                if (kv.Key == "Wood" || kv.Key == "Iron" || kv.Key == "Stone" || kv.Key == "Food")
                {
                    int maxPossible = oldValue + increment;
                    if (maxPossible > capacity)
                    {
                        newValue = capacity;
                        added = capacity - oldValue;
                        overflow = increment - added;
                        Console.WriteLine($"[资源更新] 超出上限: maxPossible={maxPossible}, 新值={newValue}, 实际增加={added}, 溢出={overflow}");
                    }
                    else
                    {
                        newValue = maxPossible;
                        added = increment;
                        Console.WriteLine($"[资源更新] 未超限: 新值={newValue}");
                    }
                }
                else
                {
                    newValue = target; // 货币直接设为目标值
                    added = increment;
                }

                resources[kv.Key] = newValue;

                result.Details[kv.Key] = new ResourceDetail
                {
                    OldValue = oldValue,
                    NewValue = newValue,
                    Requested = target, // 返回目标值
                    Added = added,
                    Overflow = overflow
                };

                if (overflow > 0)
                {
                    messages.Add($"{kv.Key} 已达到上限，实际增加了 {added}，溢出 {overflow} 被丢弃。");
                }
            }

            data["Resources"] = resources;
            await WriteDataAsync(data);

            result.Message = string.Join(" ", messages);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("buildings/upgrade")]
    public async Task<IActionResult> UpgradeBuilding([FromBody] BuildingUpgradeRequest request)
    {
        try
        {
            Console.WriteLine($"[{DateTime.Now}] 收到升级请求: Id={request?.Id}");
            if (request == null || string.IsNullOrEmpty(request.Id))
                return BadRequest(new { error = "请求无效：缺少建筑ID" });

            var doc = await ReadDataAsync();
            var root = doc.RootElement.Clone();

            var data = JsonSerializer.Deserialize<Dictionary<string, object>>(root.GetRawText());
            if (data == null || !data.ContainsKey("Buildings") || !data.ContainsKey("Resources"))
                throw new Exception("数据文件格式错误：缺少 Buildings 或 Resources 属性");

            var buildings = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(data["Buildings"].ToString());
            if (buildings == null)
                throw new Exception("无法解析 Buildings 数据");

            var building = buildings.FirstOrDefault(b =>
            {
                if (b.TryGetValue("Id", out var idObj) && idObj is JsonElement idElement)
                    return idElement.GetString() == request.Id;
                return false;
            });

            if (building == null)
                return NotFound(new { error = $"建筑 {request.Id} 不存在" });

            if (!building.TryGetValue("Level", out var levelObj) ||
                !building.TryGetValue("MaxLevel", out var maxLevelObj))
                throw new Exception("建筑数据缺少 Level 或 MaxLevel 属性");

            int currentLevel = ((JsonElement)levelObj).GetInt32();
            int maxLevel = ((JsonElement)maxLevelObj).GetInt32();

            if (currentLevel >= maxLevel)
                return BadRequest(new { error = "已达最大等级" });

            building["Level"] = currentLevel + 1;
            data["Buildings"] = buildings;

            if (request.Id == "warehouse")
            {
                var resources = JsonSerializer.Deserialize<Dictionary<string, int>>(data["Resources"].ToString());
                int newCapacity = CalculateResourceCapacity(buildings);
                resources["ResourceCapacity"] = newCapacity;

                // 截断超出新上限的资源
                if (resources["Wood"] > newCapacity) resources["Wood"] = newCapacity;
                if (resources["Iron"] > newCapacity) resources["Iron"] = newCapacity;
                if (resources["Stone"] > newCapacity) resources["Stone"] = newCapacity;
                if (resources["Food"] > newCapacity) resources["Food"] = newCapacity;

                data["Resources"] = resources;
                Console.WriteLine($"[仓库升级] 新容量: {newCapacity}");
            }

            await WriteDataAsync(data);
            Console.WriteLine($"建筑 {request.Id} 升级成功，新等级 = {currentLevel + 1}");
            return Ok(new { success = true, newLevel = currentLevel + 1 });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now}] 升级建筑异常: {ex}");
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpPost("buildings/max")]
    public async Task<IActionResult> MaxAllBuildings()
    {
        try
        {
            var doc = await ReadDataAsync();
            var root = doc.RootElement.Clone();

            var data = JsonSerializer.Deserialize<Dictionary<string, object>>(root.GetRawText());
            var buildings = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(data["Buildings"].ToString());
            var resources = JsonSerializer.Deserialize<Dictionary<string, int>>(data["Resources"].ToString());

            foreach (var b in buildings)
            {
                if (b.TryGetValue("MaxLevel", out var maxObj) && maxObj is JsonElement maxElement)
                {
                    int maxLevel = maxElement.GetInt32();
                    b["Level"] = maxLevel;
                }
            }

            int newCapacity = CalculateResourceCapacity(buildings);
            resources["ResourceCapacity"] = newCapacity;

            if (resources["Wood"] > newCapacity) resources["Wood"] = newCapacity;
            if (resources["Iron"] > newCapacity) resources["Iron"] = newCapacity;
            if (resources["Stone"] > newCapacity) resources["Stone"] = newCapacity;
            if (resources["Food"] > newCapacity) resources["Food"] = newCapacity;

            data["Buildings"] = buildings;
            data["Resources"] = resources;

            await WriteDataAsync(data);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}

public class BuildingUpgradeRequest
{
    public string Id { get; set; }
}

public class ResourceUpdateResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public Dictionary<string, ResourceDetail> Details { get; set; } = new();
}

public class ResourceDetail
{
    public int OldValue { get; set; }
    public int NewValue { get; set; }
    public int Requested { get; set; }
    public int Added { get; set; }
    public int Overflow { get; set; }
}