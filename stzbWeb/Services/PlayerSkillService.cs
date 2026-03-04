using stzbWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace stzbWeb.Services;

public class PlayerSkillService
{
    private readonly GameDataService _gameDataService;
    private List<Skill> _ownedSkills = new();
    private Dictionary<int, HashSet<int>> _equippedGeneralsBySkill = new();
    private bool _initialized = false;

    public PlayerSkillService(GameDataService gameDataService)
    {
        _gameDataService = gameDataService;
    }

    private async Task EnsureInitializedAsync()
    {
        if (_initialized) return;
        await LoadSkillsAsync();
        _initialized = true;
    }

    private async Task LoadSkillsAsync()
    {
        try
        {
            _ownedSkills = await _gameDataService.GetSkillsAsync();

            // 初始化装备记录
            _equippedGeneralsBySkill = new Dictionary<int, HashSet<int>>();
            foreach (var skill in _ownedSkills.Where(s => s.IsInnate && s.OwnerGeneralId.HasValue))
            {
                if (!_equippedGeneralsBySkill.ContainsKey(skill.Id))
                    _equippedGeneralsBySkill[skill.Id] = new HashSet<int>();
                _equippedGeneralsBySkill[skill.Id].Add(skill.OwnerGeneralId.Value);
                skill.CurrentLearnCount = 1;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"加载战法失败: {ex.Message}");
        }
    }

    public async Task<List<Skill>> GetOwnedSkillsAsync()
    {
        await EnsureInitializedAsync();
        return _ownedSkills;
    }

    public async Task<Skill> GetSkillByIdAsync(int id)
    {
        await EnsureInitializedAsync();
        return _ownedSkills.FirstOrDefault(s => s.Id == id);
    }

    public async Task<bool> CanLearnSkillAsync(int skillId, int generalId)
    {
        await EnsureInitializedAsync();
        var skill = _ownedSkills.FirstOrDefault(s => s.Id == skillId);
        if (skill == null) return false;
        if (skill.IsInnate) return skill.OwnerGeneralId == generalId;

        if (IsSkillLearnedByGeneral(skillId, generalId))
            return true;

        if (_equippedGeneralsBySkill.TryGetValue(skillId, out var generals))
            return generals.Count < skill.MaxLearnCount;
        return true;
    }

    public async Task<bool> LearnSkillAsync(int skillId, int generalId)
    {
        await EnsureInitializedAsync();
        if (!await CanLearnSkillAsync(skillId, generalId))
            return false;

        if (!IsSkillLearnedByGeneral(skillId, generalId))
        {
            if (!_equippedGeneralsBySkill.ContainsKey(skillId))
                _equippedGeneralsBySkill[skillId] = new HashSet<int>();
            _equippedGeneralsBySkill[skillId].Add(generalId);

            var skill = _ownedSkills.FirstOrDefault(s => s.Id == skillId);
            if (skill != null)
                skill.CurrentLearnCount = _equippedGeneralsBySkill[skillId].Count;
        }
        return true;
    }

    public async Task UnlearnSkillAsync(int skillId, int generalId)
    {
        await EnsureInitializedAsync();
        if (_equippedGeneralsBySkill.TryGetValue(skillId, out var generals))
        {
            generals.Remove(generalId);
            var skill = _ownedSkills.FirstOrDefault(s => s.Id == skillId);
            if (skill != null)
                skill.CurrentLearnCount = generals.Count;
        }
    }

    public bool IsSkillLearnedByGeneral(int skillId, int generalId)
    {
        return _equippedGeneralsBySkill.TryGetValue(skillId, out var generals) && generals.Contains(generalId);
    }

    public async Task<List<int>> GetLearnedGeneralsAsync(int skillId)
    {
        await EnsureInitializedAsync();
        return _equippedGeneralsBySkill.TryGetValue(skillId, out var generals)
            ? generals.ToList()
            : new List<int>();
    }
}