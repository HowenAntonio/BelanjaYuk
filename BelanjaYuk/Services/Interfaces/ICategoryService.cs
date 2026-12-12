using BelanjaYuk.DTOs.Category;

namespace BelanjaYuk.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync();
}