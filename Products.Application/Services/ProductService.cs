using Products.Application.Contracts.Repository;
using Products.Application.Contracts.Service;
using Products.Application.DTO;
using Products.Application.Extension;
using Products.Application.Filter;

namespace Products.Application.Services
{
    public class ProductService(
            IProductRepository productRepository
        )
        : IProductService
    {
        public async Task<List<ProductDto>> GetProductsAsync(CancellationToken ct = default)
        {
            var result = await productRepository.GetAllAsync(ct);

            var response = result.GetProductDtos();

            return response;
        }

        public async Task<List<ProductDto>> GetProductsOrderedAsync(ProductsFilter productsFilter, CancellationToken ct = default)
        {
            var result = await productRepository.GetProductsOrderedByPriceAsync(productsFilter, ct);

            var response = result.GetProductDtos();

            return response;
        }

        public async Task<bool> RemoveProductAsync(Guid Id, CancellationToken ct = default)
            => await productRepository.DeleteProductByIdAsync(Id, ct);

        public async Task<bool> UpdateProductAsync(ProductDto product, CancellationToken ct = default)
            => await productRepository.UpdateProductAsync(product, ct);
    }
}
