using BelanjaYuk.DTOs.Common;
using BelanjaYuk.DTOs.Product;

namespace BelanjaYuk.Services.Interfaces;

public interface IProductService
{
    Task<PagedResultDto<ProductListDto>> GetProductsAsync(ProductQueryDto query);

    Task<ProductDetailDto?> GetProductByIdAsync(string id);

    Task<ProductDetailDto> CreateProductAsync(CreateProductDto dto);
}