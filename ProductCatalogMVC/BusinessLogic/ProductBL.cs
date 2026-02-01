using ProductCatalogMVC.Models;

namespace ProductCatalogMVC.BusinessLogic
{
    public class ProductBL
    {
        private List<Product> products;

        public ProductBL()
        {
            products = new List<Product>()
            {
                new Product
                {
                    Id = 1,
                    ProductName = "iPhone 15",
                    ProductPrice = 999,
                    ImageUrl = "/css/images/iphone.jpg",
                    Description = "Latest Apple iPhone with advanced features"
                },
                new Product
                {
                    Id = 2,
                    ProductName = "AirPods Pro",
                    ProductPrice = 249,
                    ImageUrl = "/css/images/airpods.jpg",
                    Description = "Noise cancelling wireless earbuds"
                },
                new Product
                {
                    Id = 3,
                    ProductName = "iPad",
                    ProductPrice = 599,
                    ImageUrl = "/css/images/ipad.jpg",
                    Description = "Powerful tablet for work and entertainment"
                },
                new Product
                {
                    Id = 4,
                    ProductName = "MacBook Laptop",
                    ProductPrice = 1299,
                    ImageUrl = "/css/images/macbook.jpg",
                    Description = "High performance Apple laptop"
                },
                new Product
                {
                    Id = 5,
                    ProductName = "Apple Watch",
                    ProductPrice = 399,
                    ImageUrl = "/css/images/iwatch.jpg",
                    Description = "Smartwatch with health tracking"
                }
            };
        }

        public List<Product> GetAllProducts() => products;

        public Product GetProductById(int id) =>
            products.FirstOrDefault(p => p.Id == id);
    }
}
