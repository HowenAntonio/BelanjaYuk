using BelanjaYuk.DTOs.Cart;

namespace BelanjaYuk.Services.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(string userId);

    Task<CartResponseDto> AddToCartAsync(string userId, AddToCartDto dto);

    Task<CartResponseDto> UpdateCartAsync(string userId, string cartId, UpdateCartDto dto);

    Task RemoveFromCartAsync(string userId, string cartId);
}