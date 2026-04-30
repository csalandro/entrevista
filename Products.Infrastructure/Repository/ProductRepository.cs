using Products.Application.Contracts.Repository;
using Products.Application.Filter;
using Products.Domain.Model;
using Products.Infrastructure.ProductMock;

namespace Products.Infrastructure.Repository
{
    public class ProductRepository : IProductRepository
    {
        public List<Product> products;
        public ProductRepository() {
            var mockDataGenerator = new ProductsMock();

            products = mockDataGenerator.GetProducts();
        }
        public Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(products);
        }

        public Task<bool> UpdateProductAsync(Product product, CancellationToken cancellation = default)
        {
            var productToUpdate = products.FirstOrDefault(x => x.Id == product.Id);

            if(productToUpdate != null)
            {
                products.Remove(productToUpdate);

                products.Add(product);
            }
            else
                return Task.FromResult(false);

            return Task.FromResult(true);
        }

        public Task<bool> DeleteProductByIdAsync(Guid Id, CancellationToken cancellation = default)
        {
            var productToUpdate = products.FirstOrDefault(x => x.Id == Id);

            if (productToUpdate != null)
            {
                products.Remove(productToUpdate);
            }
            else
                return Task.FromResult(false);
            
            return Task.FromResult(true);
        }

        public Task<List<Product>> GetProductsOrderedByPriceAsync(ProductsFilter productsFilter, CancellationToken cancellation = default)
        {
            var result = products
                .Where(x => x.Price < productsFilter.MaximumPrice && x.Price > productsFilter.MinimumPrice)
                .ToList();

            return Task.FromResult<List<Product>>(result);
        }
    }
}
