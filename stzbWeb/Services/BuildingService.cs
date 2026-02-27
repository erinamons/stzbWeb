using stzbWeb.Models;  // 引入 Building 所在命名空间
using stzbWeb.Services;

namespace stzbWeb.Services;

public class BuildingService
{
    private Dictionary<string, Building> _buildings;
    private readonly PlayerState _playerState;
    public event Action OnBuildingsChanged;

    public BuildingService(PlayerState playerState)
    {
        _playerState = playerState;
        InitializeBuildings();
    }


    private void InitializeBuildings()
    {
        _buildings = new Dictionary<string, Building>
        {
            ["maincity"] = new Building { Id = "maincity", Name = "主城", Level = 1, MaxLevel = 8, Description = "核心建筑" },
            ["school"] = new Building { Id = "school", Name = "校场", Level = 0, MaxLevel = 5, Description = "训练士兵" },
            ["house"] = new Building { Id = "house", Name = "民居", Level = 0, MaxLevel = 20, Description = "提供铜币" },
            ["warehouse"] = new Building { Id = "warehouse", Name = "仓库", Level = 0, MaxLevel = 20, Description = "增加资源上限" },
            ["woodcamp"] = new Building { Id = "woodcamp", Name = "伐木场", Level = 0, MaxLevel = 20, Description = "生产木材" },
            ["ironcamp"] = new Building { Id = "ironcamp", Name = "炼铁场", Level = 0, MaxLevel = 20, Description = "生产铁矿" },
            ["mill"] = new Building { Id = "mill", Name = "磨坊", Level = 0, MaxLevel = 20, Description = "生产粮草" },
            ["stonecamp"] = new Building { Id = "stonecamp", Name = "采石场", Level = 0, MaxLevel = 20, Description = "生产石料" },
            ["vanguard"] = new Building { Id = "vanguard", Name = "前锋营", Level = 0, MaxLevel = 5, Description = "增强前锋" },
            ["recruit"] = new Building { Id = "recruit", Name = "募兵所", Level = 0, MaxLevel = 5, Description = "招募士兵" },
            ["market"] = new Building { Id = "market", Name = "集市", Level = 0, MaxLevel = 5, Description = "交易资源" },
            ["barracks"] = new Building { Id = "barracks", Name = "兵营", Level = 0, MaxLevel = 20, Description = "容纳更多士兵" }
        };
    }

    public List<Building> GetAllBuildings() => _buildings.Values.ToList();

    public bool CanUpgrade(string id)
    {
        var b = _buildings[id];
        return b.Level < b.MaxLevel;
    }

    private void UpdateWarehouseCapacity()
    {
        var warehouse = _buildings["warehouse"];
        int level = warehouse.Level;
        int extra = 0;
        if (level >= 1)
        {
            extra = 10000; // 1级
            for (int i = 2; i <= level; i++)
            {
                if (i <= 15) extra += 30000;
                else if (i <= 18) extra += 70000;
                else extra += 80000;
            }
        }
        // 额外容量不超过 80 万
        if (extra > 800000) extra = 800000;
        _playerState.ResourceCapacity = 5000 + extra;
    }

    public void Upgrade(string id)
    {
        if (!CanUpgrade(id)) return;
        _buildings[id].Level++;

        // 如果是仓库，更新资源上限
        if (id == "warehouse")
        {
            UpdateWarehouseCapacity();
        }

        OnBuildingsChanged?.Invoke();
    }

    // 初始化时调用，根据仓库初始等级设置容量
    public void InitializeWarehouseCapacity()
    {
        UpdateWarehouseCapacity();
    }
}