namespace OnlineJewelleryStore.Models
{
    public class CartViewModel
    {
        public int StyleCode { get; set; }
        public string ProductType { get; set; }
        public string ProductName { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }
}
