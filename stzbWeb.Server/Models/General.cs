using System.Collections.Generic;

namespace stzbWeb.Server.Models;

public class General
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Force { get; set; }
    public int Star { get; set; }
    public int Level { get; set; }
    public int Exp { get; set; }
    public int MaxExp { get; set; }
    public int Troop { get; set; }
    public int MaxTroop { get; set; }
    public int Stamina { get; set; }
    public int MaxStamina { get; set; }
    public string ArmyType { get; set; }
    public int AttackDistance { get; set; }
    public int Attack { get; set; }
    public double AttackGrowth { get; set; }
    public int Defense { get; set; }
    public double DefenseGrowth { get; set; }
    public int Strategy { get; set; }
    public double StrategyGrowth { get; set; }
    public int Siege { get; set; }
    public double SiegeGrowth { get; set; }
    public int Speed { get; set; }
    public double SpeedGrowth { get; set; }
    public string Skill { get; set; }
    public string SkillDescription { get; set; }
    public int SkillId { get; set; }
    public bool IsInArmy { get; set; }
    public string ArmyPosition { get; set; }
    public List<string> Tags { get; set; } = new();
    public int? EquippedSkillId1 { get; set; }
    public int? EquippedSkillId2 { get; set; }
    public string? ImageFileName { get; set; }   // 添加此行

}