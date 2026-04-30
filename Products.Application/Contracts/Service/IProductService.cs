using Products.Application.DTO;
using Products.Application.Filter;

namespace Products.Application.Contracts.Service
{
    public interface IProductService
    {
        public Task<List<ProductDto>> GetProductsAsync(CancellationToken ct = default!);
        public Task<bool> UpdateProductAsync(ProductDto product, CancellationToken ct = default!);
        public Task<bool> RemoveProductAsync(Guid Id, CancellationToken ct = default!);
        public Task<List<ProductDto>> GetProductsOrderedAsync(ProductsFilter productsFilter, CancellationToken ct = default!);
    }
}
