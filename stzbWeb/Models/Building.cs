namespace stzbWeb.Models
{
    public class Building
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public int MaxLevel { get; set; }
        public bool IsBuilt => Level > 0;
        public string Description { get; set; }
    }
}
