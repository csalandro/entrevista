using Products.Application.Filter;
using Products.Domain.Model;

namespace Products.Application.Contracts.Repository
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default!);
        Task<bool> UpdateProductAsync(Product product, CancellationToken cancellation = default!);
        Task<bool> DeleteProductByIdAsync(Guid Id, CancellationToken cancellation = default!);
        Task<List<Product>> GetProductsOrderedByPriceAsync(ProductsFilter productsFilter, CancellationToken cancellation = default!);
    }
}
