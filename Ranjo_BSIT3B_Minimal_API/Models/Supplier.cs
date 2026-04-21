namespace Ranjo_BSIT3B_Minimal_API.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;

        //Navigation   Property
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
