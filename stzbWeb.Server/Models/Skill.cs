using System.Collections.Generic;

namespace stzbWeb.Server.Models;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Quality { get; set; }
    public int Level { get; set; }
    public int MaxLevel { get; set; }
    public List<string> TroopType { get; set; } = new();       // 兵种类型，多选
    public string SkillType { get; set; }                       // 战法类型
    public int TriggerRate { get; set; }                        // 发动率
    public int Range { get; set; }                              // 有效距离
    public string TargetType { get; set; }                      // 目标类型
    public int? TargetCount { get; set; }                       // 群体目标数量
    public List<string> Tags { get; set; } = new();             // 标签
    public bool IsInnate { get; set; }                          // 是否为主战法（专属）
    public int? OwnerGeneralId { get; set; }                    // 专属武将ID
    public int MaxLearnCount { get; set; }                      // 最大学习次数
    public int CurrentLearnCount { get; set; }                  // 当前已学习次数

}