namespace stzbWeb.Models;

public class Building
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Level { get; set; }
    public int MaxLevel { get; set; }  // 必须包含此属性
    public bool IsBuilt => Level > 0;
    public string Description { get; set; }
}