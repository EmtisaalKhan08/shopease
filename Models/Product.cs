using Microsoft.AspNetCore.Http;
namespace ShopEase.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }

        // Optional image filename stored for the product (e.g. "facewash-1.jfif")
        public string ImageFileName { get; set; }

      
  public int CategoryId { get; set; }
        public Category Category { get; set; }
}
}
