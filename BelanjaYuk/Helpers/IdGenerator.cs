using BelanjaYuk.Data;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Helpers;

public static class IdGenerator
{
    public static async Task<string> GenerateAsync<T>(
        AppDbContext context,
        DbSet<T> dbSet,
        string propertyName,
        string prefix)
        where T : class
    {
        var lastId = await dbSet
            .OrderByDescending(x =>
                EF.Property<string>(x, propertyName))
            .Select(x =>
                EF.Property<string>(x, propertyName))
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (!string.IsNullOrEmpty(lastId) &&
            lastId.StartsWith(prefix) &&
            lastId.Length > prefix.Length &&
            int.TryParse(
                lastId.Substring(prefix.Length),
                out int lastNumber))
        {
            nextNumber = lastNumber + 1;
        }

        return $"{prefix}{nextNumber:D3}";
    }
}