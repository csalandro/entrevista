using Products.Application.DTO;
using Products.Domain.Model;

namespace Products.Application.Extension
{
    public static class ProductExtension
    {
        public static List<ProductDto> GetProductDtos(this List<Product> products)
        {
            List<ProductDto> productDtos = new List<ProductDto>();

            foreach (var product in products)
            {
                productDtos.Add(new ProductDto()
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                });
            }

            return productDtos;
        }
    }
}
 