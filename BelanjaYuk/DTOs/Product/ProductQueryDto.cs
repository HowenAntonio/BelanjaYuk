using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.DTOs.Product;

public class ProductQueryDto
{
    [RegularExpression(@"^[^<>{}]*$", ErrorMessage = "Pencarian tidak boleh mengandung simbol <>/{}.")]
    public string? Search { get; set; }

    public string? CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public string SortBy { get; set; } = "name";

    public string SortOrder { get; set; } = "asc";
}