namespace stzbWeb.Models;

public class General
{
    //图片路径（根据 ID 自动生成，假设图片格式为 .jpg）
    public string ImageFileName { get; set; }
    /// <summary>
    /// 自动生成的图片文件名，格式：card_名字_势力_兵种_ID.jpg
    /// </summary>
    public string AutoImageFileName => $"card_{Name}_{Force}_{ArmyType}_{Id}.jpg";

    /// <summary>
    /// 图片完整路径（优先使用自定义文件名，否则使用自动生成的文件名）
    /// </summary>
    public string ImageUrl => string.IsNullOrEmpty(ImageFileName)
        ? $"/images/generals/{AutoImageFileName}"
        : $"/images/generals/{ImageFileName}";

    public int Id { get; set; }
    public string Name { get; set; }               // 武将名
    public string Force { get; set; }               // 势力：魏、蜀、吴、群、晋等
    public int Star { get; set; }                    // 星级（如 3、4、5）
    public int Level { get; set; }                   // 当前等级
    public int Exp { get; set; }                      // 当前经验
    public int MaxExp { get; set; }                   // 升级所需经验（用于显示）
    public int Troop { get; set; }                    // 兵力
    public int MaxTroop { get; set; }                  // 最大兵力
    public int Stamina { get; set; }                   // 体力
    public int MaxStamina { get; set; } = 100;          // 最大体力
    public string ArmyType { get; set; }                // 兵种：骑兵、弓兵、步兵等
    public int AttackDistance { get; set; }             // 攻击距离
    public int Attack { get; set; }                     // 攻击基础值
    public double AttackGrowth { get; set; }            // 攻击成长
    public int Defense { get; set; }                    // 防御基础值
    public double DefenseGrowth { get; set; }           // 防御成长
    public int Strategy { get; set; }                   // 谋略基础值
    public double StrategyGrowth { get; set; }          // 谋略成长
    public int Siege { get; set; }                      // 攻城基础值
    public double SiegeGrowth { get; set; }             // 攻城成长
    public int Speed { get; set; }                      // 速度基础值
    public double SpeedGrowth { get; set; }             // 速度成长
    public string Skill { get; set; }                    // 自带战法名称
    public string SkillDescription { get; set; }         // 战法描述
    public int SkillId { get; set; } // 自带战法ID
    // 额外战法槽
    public int? EquippedSkillId1 { get; set; }
    public int? EquippedSkillId2 { get; set; }
    public bool IsInArmy { get; set; }                   // 是否在部队中
    public string ArmyPosition { get; set; }              // 所属部队（如“部队一”）
    /// <summary>
    /// 武将标签，例如：攻击、谋略、防御、控制、恢复、辅助、前锋、中军、大营
    /// </summary>
    public List<string> Tags { get; set; } = new();
}