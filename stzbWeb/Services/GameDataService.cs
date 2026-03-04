using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using stzbWeb.Models;

namespace stzbWeb.Services;

public class GameDataService
{
    private readonly HttpClient _http;

    public GameDataService(HttpClient http)
    {
        _http = http;
    }

    public async Task<JsonDocument> GetGameDataAsync()
    {
        var response = await _http.GetAsync("api/GameData");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonDocument.Parse(json);
    }

    public async Task<ResourceUpdateResult> UpdateResourcesAsync(Dictionary<string, int> updates)
    {
        var content = new StringContent(JsonSerializer.Serialize(updates), Encoding.UTF8, "application/json");
        var response = await _http.PostAsync("api/GameData/resources", content);
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<ResourceUpdateResult>(json, options);
        }
        else
        {
            return new ResourceUpdateResult { Success = false, Message = "请求失败" };
        }
    }

    public async Task<int?> UpgradeBuildingAsync(string id)
    {
        var content = new StringContent(JsonSerializer.Serialize(new { Id = id }), Encoding.UTF8, "application/json");
        var response = await _http.PostAsync("api/GameData/buildings/upgrade", content);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(result);
            return doc.RootElement.GetProperty("newLevel").GetInt32();
        }
        return null;
    }

    public async Task<bool> MaxAllBuildingsAsync()
    {
        var response = await _http.PostAsync("api/GameData/buildings/max", null);
        return response.IsSuccessStatusCode;
    }

    // 新增：获取战法列表
    public async Task<List<Skill>> GetSkillsAsync()
    {
        var response = await _http.GetAsync("api/GameData/skills");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Skill>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
    }
}

// 辅助类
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