namespace CosmosCrudDemo.Models
{
    public class Car
    {
        public string id { get; set; } = Guid.NewGuid().ToString();
        public string make { get; set; } = string.Empty;   // Partition key
        public string model { get; set; } = string.Empty;
        public string color { get; set; } = string.Empty;
        public int doors { get; set; }
    }
}
