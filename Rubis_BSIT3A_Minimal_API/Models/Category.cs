namespace Rubis_BSIT3A_Minimal_API.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation property: One Category can have many Products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
