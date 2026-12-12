using BelanjaYuk.Data;
using BelanjaYuk.DTOs.Common;
using BelanjaYuk.DTOs.Product;
using BelanjaYuk.Entities;
using BelanjaYuk.Helpers;
using BelanjaYuk.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<ProductListDto>> GetProductsAsync(
        ProductQueryDto query)
    {
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var trimmed = query.Search.Trim();

            if (trimmed.Length == 0)
            {
                throw new ArgumentException(
                    "Pencarian tidak boleh hanya spasi.");
            }
        }

        var productsQuery = _context.MsProducts
            .Include(x => x.Category)
            .Include(x => x.Images)
            .Where(x => x.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            productsQuery = productsQuery.Where(x =>
                x.ProductName.Contains(query.Search) ||
                x.ProductDesc.Contains(query.Search));
        }

        if (!string.IsNullOrWhiteSpace(query.CategoryId))
        {
            productsQuery = productsQuery.Where(x =>
                x.IdCategory == query.CategoryId);
        }

        var totalItems = await productsQuery.CountAsync();

        var totalPages = (int)Math.Ceiling(
            totalItems / (double)query.PageSize);

        if (query.SortBy.ToLower() == "price")
        {
            productsQuery = query.SortOrder.ToLower() == "desc"
                ? productsQuery.OrderByDescending(x => x.Price)
                : productsQuery.OrderBy(x => x.Price);
        }
        else if (query.SortBy.ToLower() == "qty")
        {
            productsQuery = query.SortOrder.ToLower() == "desc"
                ? productsQuery.OrderByDescending(x => x.Qty)
                : productsQuery.OrderBy(x => x.Qty);
        }
        else
        {
            productsQuery = query.SortOrder.ToLower() == "desc"
                ? productsQuery.OrderByDescending(x => x.ProductName)
                : productsQuery.OrderBy(x => x.ProductName);
        }

        var products = await productsQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new ProductListDto
            {
                IdProduct = x.IdProduct,
                ProductName = x.ProductName,
                ProductDesc = x.ProductDesc,
                Price = x.Price,
                DiscountProduct = x.DiscountProduct,
                Qty = x.Qty,
                Category = x.Category.CategoryName,
                Image = x.Images
                    .Select(i => i.ProductImage)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return new PagedResultDto<ProductListDto>
        {
            Data = products,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }

    public async Task<ProductDetailDto?> GetProductByIdAsync(string id)
    {
        return await _context.MsProducts
            .Include(x => x.Category)
            .Include(x => x.Images)
            .Where(x => x.IdProduct == id && x.IsActive)
            .Select(x => new ProductDetailDto
            {
                IdProduct = x.IdProduct,
                ProductName = x.ProductName,
                ProductDesc = x.ProductDesc,
                Price = x.Price,
                DiscountProduct = x.DiscountProduct,
                Qty = x.Qty,
                Category = x.Category.CategoryName,
                Images = x.Images
                    .Select(i => i.ProductImage)
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProductDetailDto> CreateProductAsync(
        CreateProductDto dto)
    {
        var category = await _context.LtCategories
            .FirstOrDefaultAsync(x =>
                x.IdCategory == dto.IdCategory &&
                x.IsActive);

        if (category == null)
        {
            throw new KeyNotFoundException(
                "Category not found");
        }

        var seller = await _context.MsUserSellers
            .FirstOrDefaultAsync(x =>
                x.IdUserSeller == dto.IdUserSeller &&
                x.IsActive);

        if (seller == null)
        {
            throw new KeyNotFoundException(
                "Seller not found");
        }

        var productId = await IdGenerator.GenerateAsync(
            _context,
            _context.MsProducts,
            nameof(MsProduct.IdProduct),
            "P");

        var product = new MsProduct
        {
            IdProduct = productId,
            IdUserSeller = dto.IdUserSeller,
            IdCategory = dto.IdCategory,

            ProductName = dto.ProductName,
            ProductDesc = dto.ProductDesc,
            Price = dto.Price,
            DiscountProduct = dto.DiscountProduct,
            Qty = dto.Qty,

            DateIn = DateTime.UtcNow,
            UserIn = dto.IdUserSeller,
            IsActive = true
        };

        _context.MsProducts.Add(product);

        foreach (var image in dto.Images)
        {
            var idProductImages = await IdGenerator.GenerateAsync(
                _context,
                _context.TrProductImages,
                nameof(TrProductImages.IdProductImages),
                "IMG");

            var productImage = new TrProductImages
            {
                IdProductImages = idProductImages,
                IdProduct = productId,
                ProductImage = image,

                DateIn = DateTime.UtcNow,
                UserIn = dto.IdUserSeller,
                IsActive = true
            };

            _context.TrProductImages.Add(productImage);
        }

        await _context.SaveChangesAsync();

        return new ProductDetailDto
        {
            IdProduct = product.IdProduct,
            ProductName = product.ProductName,
            ProductDesc = product.ProductDesc,
            Price = product.Price,
            DiscountProduct = product.DiscountProduct,
            Qty = product.Qty,
            Category = category.CategoryName,
            Images = dto.Images
        };
    }
}