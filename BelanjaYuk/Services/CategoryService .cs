using BelanjaYuk.Data;
using BelanjaYuk.DTOs.Category;
using BelanjaYuk.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>>
        GetCategoriesAsync()
    {
        return await _context.LtCategories
            .Where(x => x.IsActive)
            .OrderBy(x => x.CategoryName)
            .Select(x => new CategoryDto
            {
                IdCategory = x.IdCategory,
                CategoryName = x.CategoryName
            })
            .ToListAsync();
    }
}