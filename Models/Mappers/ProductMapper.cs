using DemoMat.Entities;
using DemoMat.Models.Dtos;
using DemoMat.Models.Forms;

namespace DemoMat.Models.Mappers
{
    public static class ProductMapper
    {
        public static ProductDto ToDto(this Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock
            };
        }

        public static ProductShortDto ToShortDto(this Product product)
        {
            return new ProductShortDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };
        }

        public static Product ToEntity(this ProductForm form)
        {
            return new Product
            {
                Name = form.Name,
                Description = form.Description,
                Price = form.Price,
                Stock = 0 // Default stock value, can be set later
            };
        }
    }
}
