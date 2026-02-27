using stzbWeb.Models;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace stzbWeb.Services;

public class GeneralService
{
    private readonly HttpClient _http;
    private readonly PlayerSkillService _playerSkillService;
    private static List<General>? _cachedGenerals = null;

    public GeneralService(HttpClient http, PlayerSkillService playerSkillService)
    {
        _http = http;
        _playerSkillService = playerSkillService;
    }

    public async Task<List<General>> GetAllGeneralsAsync()
    {
        if (_cachedGenerals == null) await LoadGeneralsAsync();
        return _cachedGenerals ?? new List<General>();
    }

    public async Task<General?> GetGeneralByIdAsync(int id)
    {
        if (_cachedGenerals == null) await LoadGeneralsAsync();
        return _cachedGenerals?.Find(g => g.Id == id);
    }

    private async Task LoadGeneralsAsync()
    {
        try
        {
            var json = await _http.GetStringAsync("data/generals.json");
            Console.WriteLine("原始JSON: " + json); // 输出到浏览器控制台
            _cachedGenerals = JsonSerializer.Deserialize<List<General>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<General>();
            if (_cachedGenerals.Any())
            {
                var first = _cachedGenerals[0];
                Console.WriteLine($"反序列化后: Id={first.Id}, Name={first.Name}, SkillId={first.SkillId}");
                // 输出所有属性，检查是否有 SkillId
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"加载武将数据失败: {ex.Message}");
            _cachedGenerals = new List<General>();
        }
    }

    // 返回 bool 表示是否成功（次数足够）
    public bool EquipSkill(int generalId, int targetSlot, int skillId)
    {
        var general = _cachedGenerals?.FirstOrDefault(g => g.Id == generalId);
        if (general == null) return false;

        // 检查战法是否已被当前武将装备在其他槽位
        int? sourceSlot = null;
        if (general.EquippedSkillId1 == skillId) sourceSlot = 1;
        else if (general.EquippedSkillId2 == skillId) sourceSlot = 2;

        // 如果是移动（同一武将，不同槽）
        if (sourceSlot.HasValue)
        {
            if (sourceSlot == targetSlot) return true; // 已在目标槽，无需操作

            // 正确交换两个槽位的战法
            if (sourceSlot == 1 && targetSlot == 2)
            {
                // 从槽1移动到槽2：槽2变为skillId，槽1变为原来槽2的值
                int? oldSlot2 = general.EquippedSkillId2;
                general.EquippedSkillId2 = skillId;
                general.EquippedSkillId1 = oldSlot2;
            }
            else if (sourceSlot == 2 && targetSlot == 1)
            {
                // 从槽2移动到槽1：槽1变为skillId，槽2变为原来槽1的值
                int? oldSlot1 = general.EquippedSkillId1;
                general.EquippedSkillId1 = skillId;
                general.EquippedSkillId2 = oldSlot1;
            }
            return true;
        }
        else
        {
            // 新装备：先卸下目标槽的旧战法（如果有）
            int? oldSkillId = targetSlot == 1 ? general.EquippedSkillId1 : general.EquippedSkillId2;
            if (oldSkillId.HasValue)
            {
                _playerSkillService.UnlearnSkill(oldSkillId.Value, generalId);
            }

            // 尝试学习新战法
            if (!_playerSkillService.LearnSkill(skillId, generalId))
            {
                // 学习失败，恢复旧战法
                if (oldSkillId.HasValue)
                {
                    _playerSkillService.LearnSkill(oldSkillId.Value, generalId);
                }
                return false;
            }

            // 装备到目标槽
            if (targetSlot == 1)
                general.EquippedSkillId1 = skillId;
            else
                general.EquippedSkillId2 = skillId;

            return true;
        }
    }

    public void UpdateGeneral(General general)
    {
        if (_cachedGenerals == null) return;
        var index = _cachedGenerals.FindIndex(g => g.Id == general.Id);
        if (index >= 0) _cachedGenerals[index] = general;
    }
}