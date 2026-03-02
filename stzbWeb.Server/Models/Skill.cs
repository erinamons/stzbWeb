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
    public string TroopType { get; set; }
    public string SkillType { get; set; }
    public int TriggerRate { get; set; }
    public int Range { get; set; }
    public string TargetType { get; set; }
    public List<string> Tags { get; set; } = new();
    public bool IsInnate { get; set; }
    public int? OwnerGeneralId { get; set; }
    public int MaxLearnCount { get; set; }
    public int CurrentLearnCount { get; set; }
}