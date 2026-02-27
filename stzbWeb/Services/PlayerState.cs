using System;

namespace stzbWeb.Services;

public class PlayerState
{
    // 货币上限 9999万
    private const int JadeCap = 99_990_000;
    private const int CoinCap = 99_990_000;

    // 玩家基本信息
    public string PlayerName { get; set; } = "率土之滨";
    public string UserId { get; set; } = "10086"; // 用户ID，仅展示

    // 资源（初始值调整）
    private int _wood = 5000;
    private int _iron = 5000;
    private int _stone = 5000;
    private int _food = 5000;
    private int _jade = 168;
    private int _coin = 5240;
    private int _resourceCapacity = 5000; // 初始上限

    public int Wood
    {
        get => _wood;
        private set => _wood = value;
    }
    public int Iron
    {
        get => _iron;
        private set => _iron = value;
    }
    public int Stone
    {
        get => _stone;
        private set => _stone = value;
    }
    public int Food
    {
        get => _food;
        private set => _food = value;
    }
    public int Jade
    {
        get => _jade;
        set
        {
            if (value > JadeCap) value = JadeCap;
            if (_jade != value)
            {
                _jade = value;
                NotifyStateChanged();
            }
        }
    }

    public int Coin
    {
        get => _coin;
        set
        {
            if (value > CoinCap) value = CoinCap;
            if (_coin != value)
            {
                _coin = value;
                NotifyStateChanged();
            }
        }
    }


    public int ResourceCapacity
    {
        get => _resourceCapacity;
        set
        {
            if (_resourceCapacity != value)
            {
                _resourceCapacity = value;
                // 调整现有资源不超过新容量
                Wood = Math.Min(Wood, value);
                Iron = Math.Min(Iron, value);
                Stone = Math.Min(Stone, value);
                Food = Math.Min(Food, value);
                NotifyStateChanged();
            }
        }
    }
    // 势力值、领地数量（示例）
    public int Power { get; set; } = 1250;
    public int Territory { get; set; } = 8;

    public event Action OnChange;

    private void SetResource(ref int field, int newValue, int capacity)
    {
        if (field != newValue)
        {
            if (newValue > capacity)
                newValue = capacity; // 自动截断到上限，或者我们可以返回bool，但这里用自动截断
            field = newValue;
            NotifyStateChanged();
        }
    }

    // 返回 bool 表示操作是否成功（是否因上限而失败）
    public bool TryAddWood(int amount)
    {
        int newValue = Wood + amount;
        if (newValue > ResourceCapacity)
            return false;
        Wood = newValue;
        return true;
    }

    public bool TryAddIron(int amount)
    {
        int newValue = Iron + amount;
        if (newValue > ResourceCapacity)
            return false;
        Iron = newValue;
        return true;
    }

    public bool TryAddStone(int amount)
    {
        int newValue = Stone + amount;
        if (newValue > ResourceCapacity)
            return false;
        Stone = newValue;
        return true;
    }

    public bool TryAddFood(int amount)
    {
        int newValue = Food + amount;
        if (newValue > ResourceCapacity)
            return false;
        Food = newValue;
        return true;
    }

    // 尝试同时增加四种基础资源，返回是否全部成功
    public bool TryAddAllResources(int amount)
    {
        int maxAddWood = ResourceCapacity - Wood;
        int maxAddIron = ResourceCapacity - Iron;
        int maxAddStone = ResourceCapacity - Stone;
        int maxAddFood = ResourceCapacity - Food;

        if (amount <= maxAddWood && amount <= maxAddIron && amount <= maxAddStone && amount <= maxAddFood)
        {
            Wood += amount;
            Iron += amount;
            Stone += amount;
            Food += amount;
            return true;
        }
        else
        {
            // 不能全部增加，则增加到各自上限（即拉满）
            Wood = ResourceCapacity;
            Iron = ResourceCapacity;
            Stone = ResourceCapacity;
            Food = ResourceCapacity;
            return false;
        }
    }


    // 资源操作方法
    public void AddJade(int amount)
    {
        int newValue = Jade + amount;
        if (newValue > JadeCap) newValue = JadeCap;
        Jade = newValue; // 通过setter会触发截断和通知
    }

    public void AddCoin(int amount)
    {
        int newValue = Coin + amount;
        if (newValue > CoinCap) newValue = CoinCap;
        Coin = newValue;
    }

    public void SetJade(int value)
    {
        Jade = value; // setter会处理上限
    }
    public void SetCoin(int value)
    {
        Coin = value;
    }

    // 单独设置资源的方法（后台用），也返回bool
    public bool SetWood(int value)
    {
        if (value > ResourceCapacity) return false;
        Wood = value;
        return true;
    }
    public bool SetIron(int value)
    {
        if (value > ResourceCapacity) return false;
        Iron = value;
        return true;
    }
    public bool SetStone(int value)
    {
        if (value > ResourceCapacity) return false;
        Stone = value;
        return true;
    }
    public bool SetFood(int value)
    {
        if (value > ResourceCapacity) return false;
        Food = value;
        return true;
    }


    // 批量增加所有基础资源
    public void AddAllResources(int amount)
    {
        Wood += amount;
        Iron += amount;
        Stone += amount;
        Food += amount;
        NotifyStateChanged();
    }

    public int AddWood(int amount)
    {
        int before = Wood;
        Wood = Math.Min(Wood + amount, ResourceCapacity);
        return Wood - before;
    }

    public int AddIron(int amount)
    {
        int before = Iron;
        Iron = Math.Min(Iron + amount, ResourceCapacity);
        return Iron - before;
    }

    public int AddStone(int amount)
    {
        int before = Stone;
        Stone = Math.Min(Stone + amount, ResourceCapacity);
        return Stone - before;
    }

    public int AddFood(int amount)
    {
        int before = Food;
        Food = Math.Min(Food + amount, ResourceCapacity);
        return Food - before;
    }

    // 修改玩家名称
    public void SetPlayerName(string newName)
    {
        PlayerName = newName;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}