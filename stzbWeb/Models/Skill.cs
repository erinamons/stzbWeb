namespace stzbWeb.Models;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }          // 战法描述（基础效果）
    public string Quality { get; set; }               // 品质：S, A, B, C
    public string TroopType { get; set; }             // 兵种类型：骑兵、弓兵、步兵等
    public string SkillType { get; set; }              // 战法类型：主动、被动、追击、指挥
    public int TriggerRate { get; set; }               // 发动率（百分比，0-100）
    public int Range { get; set; }                     // 有效距离（整数）
    public string TargetType { get; set; }             // 目标类型：敌军单体、敌军群体、我军单体等
    public int Level { get; set; } = 1;                // 当前等级（1-10）
    public int MaxLevel { get; set; } = 10;            // 最大等级
    public List<string> Tags { get; set; } = new();   // 标签，如“攻击”、“控制”

    // 战法效果每级提升的描述（可选）
    public string LevelUpDescription { get; set; }     // 如“每级提升5%伤害”

    /// <summary>
    /// 是否为专属战法（武将自带）
    /// </summary>
    public bool IsInnate { get; set; } = false;

    /// <summary>
    /// 如果为专属战法，此字段记录拥有该战法的武将ID
    /// </summary>
    public int? OwnerGeneralId { get; set; }

    /// <summary>
    /// 最大可学习次数（0表示不可学习，1表示只能一个武将学，2表示可两个武将学等）
    /// </summary>
    public int MaxLearnCount { get; set; } = 1; // 默认1次

    /// <summary>
    /// 当前已学习次数（即已被多少武将装备）
    /// </summary>
    public int CurrentLearnCount { get; set; } = 0; 
}