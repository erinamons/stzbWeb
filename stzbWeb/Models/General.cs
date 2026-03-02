using System.Collections.Generic;

namespace stzbWeb.Models;

public class General
{
    // 图片相关
    public string? ImageFileName { get; set; }  // 自定义图片文件名（如 "caocao.png"），为空则自动生成
    public string ImageUrl
    {
        get
        {
            if (!string.IsNullOrEmpty(ImageFileName))
                return $"/images/generals/{ImageFileName}";

            // 如果名称、势力、兵种任一为空，或 ID 为 0，则返回默认图片
            if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Force) || string.IsNullOrEmpty(ArmyType) || Id == 0)
                return "/images/generals/default-general.jpg";

            return $"/images/generals/card_{Name}_{Force}_{ArmyType}_{Id}.jpg";
        }
    }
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
}