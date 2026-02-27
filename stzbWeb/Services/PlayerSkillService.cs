using stzbWeb.Models;
using System.Collections.Generic;
using System.Linq;

namespace stzbWeb.Services;

public class PlayerSkillService
{
    private List<Skill> _ownedSkills;
    // 战法ID -> 已装备该战法的武将ID列表（HashSet避免重复）
    private Dictionary<int, HashSet<int>> _equippedGeneralsBySkill;

    public PlayerSkillService()
    {
        // 初始化战法列表（需设置 MaxLearnCount）
        _ownedSkills = new List<Skill>
        {
            new Skill { Id = 1, Name = "魏武之世", Description = "敌军全体全属性下降", Quality = "S", Level = 1, MaxLevel = 10,
                        TroopType = "骑兵", SkillType = "指挥", TriggerRate = 100, Range = 5, TargetType = "敌军全体",
                        Tags = new List<string> { "谋略", "群体" }, IsInnate = true, OwnerGeneralId = 100000,
                        MaxLearnCount = 1 }, // 专属战法只能被一个人学（即自己）
            new Skill { Id = 2, Name = "突袭", Description = "攻击后使敌军混乱", Quality = "A", Level = 1, MaxLevel = 10,
                        TroopType = "骑兵", SkillType = "主动", TriggerRate = 40, Range = 2, TargetType = "敌军单体",
                        Tags = new List<string> { "控制", "攻击" }, IsInnate = true, OwnerGeneralId = 100001,
                        MaxLearnCount = 1 },
            new Skill { Id = 3, Name = "白衣渡江", Description = "群体攻击", Quality = "S", Level = 1, MaxLevel = 10,
                        TroopType = "弓兵", SkillType = "主动", TriggerRate = 30, Range = 4, TargetType = "敌军群体",
                        Tags = new List<string> { "谋略", "群体" }, IsInnate = true, OwnerGeneralId = 100002,
                        MaxLearnCount = 1 },
            new Skill { Id = 4, Name = "战必断金", Description = "封禁普攻", Quality = "B", Level = 1, MaxLevel = 10,
                        TroopType = "全兵种", SkillType = "指挥", TriggerRate = 100, Range = 3, TargetType = "敌军单体",
                        Tags = new List<string> { "控制", "被动" }, IsInnate = false,
                        MaxLearnCount = 3 }, // 可被3个武将学习
            new Skill { Id = 5, Name = "重整旗鼓", Description = "回复兵力", Quality = "A", Level = 1, MaxLevel = 10,
                        TroopType = "全兵种", SkillType = "指挥", TriggerRate = 100, Range = 0, TargetType = "我军群体",
                        Tags = new List<string> { "恢复", "指挥" }, IsInnate = false,
                        MaxLearnCount = 2 },
        };

        _equippedGeneralsBySkill = new Dictionary<int, HashSet<int>>();

        // 初始化专属战法的装备记录
        foreach (var skill in _ownedSkills.Where(s => s.IsInnate && s.OwnerGeneralId.HasValue))
        {
            if (!_equippedGeneralsBySkill.ContainsKey(skill.Id))
                _equippedGeneralsBySkill[skill.Id] = new HashSet<int>();
            _equippedGeneralsBySkill[skill.Id].Add(skill.OwnerGeneralId.Value);
            skill.CurrentLearnCount = 1; // 专属战法已学习
        }
    }

    public List<Skill> GetOwnedSkills() => _ownedSkills;

    public Skill GetSkillById(int id) => _ownedSkills.FirstOrDefault(s => s.Id == id);

    public bool CanLearnSkill(int skillId, int generalId)
    {
        var skill = GetSkillById(skillId);
        if (skill == null) return false;
        if (skill.IsInnate) return skill.OwnerGeneralId == generalId;

        // 如果当前武将已学习，则允许移动
        if (IsSkillLearnedByGeneral(skillId, generalId))
            return true;

        // 否则检查学习次数上限
        if (_equippedGeneralsBySkill.TryGetValue(skillId, out var generals))
            return generals.Count < skill.MaxLearnCount;
        return true;
    }

    // 学习战法（装备）
    public bool LearnSkill(int skillId, int generalId)
    {
        if (!CanLearnSkill(skillId, generalId))
            return false;

        // 避免重复添加（移动情况下不会进入此处，因为已学习时 CanLearnSkill 返回 true，但这里需要判断）
        if (!IsSkillLearnedByGeneral(skillId, generalId))
        {
            if (!_equippedGeneralsBySkill.ContainsKey(skillId))
                _equippedGeneralsBySkill[skillId] = new HashSet<int>();
            _equippedGeneralsBySkill[skillId].Add(generalId);

            var skill = GetSkillById(skillId);
            if (skill != null)
                skill.CurrentLearnCount = _equippedGeneralsBySkill[skillId].Count;
        }
        // 如果已学习，什么也不做（保持次数不变）
        return true;
    }

    // 卸下战法
    public void UnlearnSkill(int skillId, int generalId)
    {
        if (_equippedGeneralsBySkill.TryGetValue(skillId, out var generals))
        {
            generals.Remove(generalId);
            var skill = GetSkillById(skillId);
            if (skill != null)
                skill.CurrentLearnCount = generals.Count;
        }
    }

    public bool IsSkillLearnedByGeneral(int skillId, int generalId)
    {
        return _equippedGeneralsBySkill.TryGetValue(skillId, out var generals) && generals.Contains(generalId);
    }

    // 获取已学习该战法的武将ID列表
    public List<int> GetLearnedGenerals(int skillId)
    {
        return _equippedGeneralsBySkill.TryGetValue(skillId, out var generals)
            ? generals.ToList()
            : new List<int>();
    }

    // 升级战法（暂不实现）
    public void LevelUpSkill(int skillId) { /* ... */ }
}