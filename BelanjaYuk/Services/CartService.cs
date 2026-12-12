using BelanjaYuk.Data;
using BelanjaYuk.DTOs.Cart;
using BelanjaYuk.Entities;
using BelanjaYuk.Helpers;
using BelanjaYuk.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _context;

    public CartService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CartResponseDto> GetCartAsync(
        string userId)
    {
        return await BuildCartAsync(userId);
    }

    public async Task<CartResponseDto> AddToCartAsync(
    string userId,
    AddToCartDto dto)
    {
        if (dto.Qty <= 0)
        {
            throw new InvalidOperationException(
                "Quantity minimal 1.");
        }

        if (dto.Qty > 99)
        {
            throw new InvalidOperationException(
                "Quantity maksimal 99.");
        }

        var product = await _context.MsProducts
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x =>
                x.IdProduct == dto.IdProduct &&
                x.IsActive);

        if (product == null)
        {
            throw new KeyNotFoundException(
                "Product tidak ditemukan.");
        }

        if (product.Qty < dto.Qty)
        {
            throw new InvalidOperationException(
                "Stock tidak mencukupi.");
        }

        // Cari cart berdasarkan User + Product
        // Jangan filter IsActive di sini karena database
        // memiliki unique index pada IdUser + IdProduct.
        var cart = await _context.TrBuyerCarts
            .FirstOrDefaultAsync(x =>
                x.IdUser == userId &&
                x.IdProduct == dto.IdProduct);

        if (cart == null)
        {
            // Belum pernah ada di cart
            var idBuyerCart = await IdGenerator.GenerateAsync(
                _context,
                _context.TrBuyerCarts,
                nameof(TrBuyerCart.IdBuyerCart),
                "CART");

            cart = new TrBuyerCart
            {
                IdBuyerCart = idBuyerCart,
                IdUser = userId,
                IdProduct = dto.IdProduct,
                Qty = dto.Qty,
                DateIn = DateTime.UtcNow,
                UserIn = userId,
                IsActive = true
            };

            _context.TrBuyerCarts.Add(cart);
        }
        else
        {
            // Cart sudah pernah ada
            var newQty = cart.IsActive
                ? cart.Qty + dto.Qty
                : dto.Qty;

            if (newQty > 99)
            {
                throw new InvalidOperationException(
                    "Quantity maksimal 99.");
            }

            if (newQty > product.Qty)
            {
                throw new InvalidOperationException(
                    "Stock tidak mencukupi.");
            }

            cart.Qty = newQty;

            // Kalau sebelumnya inactive,
            // aktifkan kembali.
            cart.IsActive = true;

            cart.DateUp = DateTime.UtcNow;
            cart.UserUp = userId;
        }

        await _context.SaveChangesAsync();

        return await BuildCartAsync(userId);
    }

    public async Task<CartResponseDto> UpdateCartAsync(
        string userId,
        string cartId,
        UpdateCartDto dto)
    {
        var cart = await _context.TrBuyerCarts
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x =>
                x.IdBuyerCart == cartId &&
                x.IdUser == userId &&
                x.IsActive);

        if (cart == null)
        {
            throw new KeyNotFoundException(
                "Cart item not found.");
        }

        if (dto.Qty > cart.Product.Qty)
        {
            throw new InvalidOperationException(
                "Stock tidak mencukupi.");
        }

        cart.Qty = dto.Qty;
        cart.DateUp = DateTime.UtcNow;
        cart.UserUp = userId;

        await _context.SaveChangesAsync();

        return await BuildCartAsync(userId);
    }

    public async Task RemoveFromCartAsync(
        string userId,
        string cartId)
    {
        var cart = await _context.TrBuyerCarts
            .FirstOrDefaultAsync(x =>
                x.IdBuyerCart == cartId &&
                x.IdUser == userId &&
                x.IsActive);

        if (cart == null)
        {
            throw new KeyNotFoundException(
                "Cart item not found.");
        }

        cart.IsActive = false;
        cart.DateUp = DateTime.UtcNow;
        cart.UserUp = userId;

        await _context.SaveChangesAsync();
    }

    private async Task<CartResponseDto> BuildCartAsync(
        string userId)
    {
        var items = await _context.TrBuyerCarts
            .Where(x =>
                x.IdUser == userId &&
                x.IsActive)
            .Include(x => x.Product)
                .ThenInclude(x => x.Images)
            .Select(x => new CartItemDto
            {
                IdBuyerCart = x.IdBuyerCart,
                IdProduct = x.IdProduct,

                ProductName = x.Product.ProductName,

                Image = x.Product.Images
                    .Select(i => i.ProductImage)
                    .FirstOrDefault(),

                Price = x.Product.Price,

                DiscountProduct =
                    x.Product.DiscountProduct,

                PriceAfterDiscount =
                    Math.Max(
                        0,
                        x.Product.Price -
                        x.Product.DiscountProduct),

                Qty = x.Qty,

                Subtotal =
                    Math.Max(
                        0,
                        x.Product.Price -
                        x.Product.DiscountProduct)
                    * x.Qty
            })
            .ToListAsync();

        var subtotal = items.Sum(x => x.Subtotal);

        var discount = items.Sum(
            x => x.DiscountProduct * x.Qty);

        const decimal shippingCost = 0;

        return new CartResponseDto
        {
            Items = items,
            Subtotal = subtotal,
            TotalDiscount = discount,
            ShippingCost = shippingCost,
            Total = subtotal + shippingCost
        };
    }
}