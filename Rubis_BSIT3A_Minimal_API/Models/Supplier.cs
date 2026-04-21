namespace Rubis_BSIT3A_Minimal_API.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;

        // Navigation property: One Supplier can have many Products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
