using Products.Domain.Model;

namespace Products.Infrastructure.ProductMock
{
    public class ProductsMock
    {
        public List<Product> products = new List<Product>() {
                new Product()
                {
                    Id = Guid.NewGuid(),
                            Name = "Mouse",
                            Description = "Flat clicker",
                            Price = 99
                        },
                        new Product()
                {
                    Id = Guid.NewGuid(),
                            Name = "Teclado",
                            Description = "escribiir",
                            Price = 100
                        },
                        new Product()
                {
                    Id = Guid.NewGuid(),
                            Name = "CPU",
                            Description = "Computer",
                            Price = 1000
                }
        };
        public List<Product> GetProducts()
        {
            return products;
        }
    }
}
