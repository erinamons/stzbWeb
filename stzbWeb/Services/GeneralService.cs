using stzbWeb.Models;
using System;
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
            var url = $"data/generals.json?t={DateTime.Now.Ticks}";
            var json = await _http.GetStringAsync(url);
            _cachedGenerals = JsonSerializer.Deserialize<List<General>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<General>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"加载武将数据失败: {ex.Message}");
            _cachedGenerals = new List<General>();
        }
    }

    public void InvalidateCache()
    {
        _cachedGenerals = null;
    }

    public async Task<bool> EquipSkillAsync(int generalId, int targetSlot, int skillId)
    {
        var general = _cachedGenerals?.FirstOrDefault(g => g.Id == generalId);
        if (general == null) return false;

        int? sourceSlot = null;
        if (general.EquippedSkillId1 == skillId) sourceSlot = 1;
        else if (general.EquippedSkillId2 == skillId) sourceSlot = 2;

        if (sourceSlot.HasValue)
        {
            if (sourceSlot == targetSlot) return true;

            if (sourceSlot == 1 && targetSlot == 2)
            {
                int? otherSkillId = general.EquippedSkillId2;
                general.EquippedSkillId2 = skillId;
                general.EquippedSkillId1 = otherSkillId;
            }
            else if (sourceSlot == 2 && targetSlot == 1)
            {
                int? otherSkillId = general.EquippedSkillId1;
                general.EquippedSkillId1 = skillId;
                general.EquippedSkillId2 = otherSkillId;
            }
            return true;
        }
        else
        {
            int? oldSkillId = targetSlot == 1 ? general.EquippedSkillId1 : general.EquippedSkillId2;
            if (oldSkillId.HasValue)
            {
                await _playerSkillService.UnlearnSkillAsync(oldSkillId.Value, generalId);
            }

            if (!await _playerSkillService.LearnSkillAsync(skillId, generalId))
            {
                if (oldSkillId.HasValue)
                {
                    await _playerSkillService.LearnSkillAsync(oldSkillId.Value, generalId);
                }
                return false;
            }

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