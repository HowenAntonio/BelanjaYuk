using BelanjaYuk.Data;
using BelanjaYuk.DTOs.Transaction;
using BelanjaYuk.Entities;
using BelanjaYuk.Helpers;
using BelanjaYuk.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;

    public TransactionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TransactionDto>> GetTransactionsAsync(
        string userId)
    {
        return await _context.TrBuyerTransactions
            .Where(x => x.IdUser == userId && x.IsActive)
            .Include(x => x.Payment)
            .Include(x => x.Details)
            .OrderByDescending(x => x.DateIn)
            .Select(x => new TransactionDto
            {
                IdBuyerTransaction = x.IdBuyerTransaction,
                Payment = x.Payment.PaymentName,
                FinalPrice = x.FinalPrice,
                Details = x.Details
                    .Where(d => d.IsActive)
                    .Select(d => new TransactionDetailDto
                    {
                        IdProduct = d.IdProduct,
                        ProductName = d.Product.ProductName,
                        Qty = d.Qty,
                        PriceProduct = d.PriceProduct,
                        DiscountProduct = d.DiscountProduct,
                        Subtotal =
                            Math.Max(0, d.PriceProduct - d.DiscountProduct)
                            * d.Qty
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<TransactionDto> CheckoutAsync(
    string userId,
    CheckoutDto dto)
{
    var payment = await _context.LtPayments
        .FirstOrDefaultAsync(x =>
            x.IdPayment == dto.IdPayment &&
            x.IsActive);

    if (payment == null)
    {
        throw new KeyNotFoundException(
            "Metode pembayaran tidak ditemukan.");
    }

    var cartItems = await _context.TrBuyerCarts
        .Where(x =>
            x.IdUser == userId &&
            x.IsActive)
        .Include(x => x.Product)
        .ToListAsync();

    if (cartItems.Count == 0)
    {
        throw new InvalidOperationException(
            "Keranjang kosong.");
    }

    foreach (var item in cartItems)
    {
        if (!item.Product.IsActive)
        {
            throw new InvalidOperationException(
                $"Product {item.Product.ProductName} tidak tersedia.");
        }

        if (item.Qty < 1 || item.Qty > 99)
        {
            throw new InvalidOperationException(
                $"Quantity {item.Product.ProductName} tidak valid.");
        }

        if (item.Qty > item.Product.Qty)
        {
            throw new InvalidOperationException(
                $"Stock {item.Product.ProductName} tidak mencukupi.");
        }
    }

    await using var transaction =
        await _context.Database.BeginTransactionAsync();

    try
    {
        // Generate transaction ID
        var transactionId = await IdGenerator.GenerateAsync(
            _context,
            _context.TrBuyerTransactions,
            nameof(TrBuyerTransaction.IdBuyerTransaction),
            "TXN");

        // Generate ID detail pertama
        var lastDetailId = await IdGenerator.GenerateAsync(
            _context,
            _context.TrBuyerTransactionDetails,
            nameof(TrBuyerTransactionDetail.IdBuyerTransactionDetail),
            "TXD");

        var lastNumber = 0;

        if (lastDetailId.StartsWith("TXD") &&
            int.TryParse(
                lastDetailId.Substring(3),
                out var parsedNumber))
        {
            lastNumber = parsedNumber;
        }

        decimal finalPrice = 0;

        var transactionDetails =
            new List<TrBuyerTransactionDetail>();

        var now = DateTime.UtcNow;

        foreach (var item in cartItems)
        {
            var price = item.Product.Price;

            var discount = item.Product.DiscountProduct;

            var priceAfterDiscount =
                Math.Max(0, price - discount);

            var subtotal =
                priceAfterDiscount * item.Qty;

            finalPrice += subtotal;

            // Increment ID secara lokal
            lastNumber++;

            var idBuyerTransactionDetail =
                $"TXD{lastNumber:D3}";

            var detail =
                new TrBuyerTransactionDetail
                {
                    IdBuyerTransactionDetail =
                        idBuyerTransactionDetail,

                    IdBuyerTransaction =
                        transactionId,

                    IdProduct =
                        item.IdProduct,

                    Qty =
                        item.Qty,

                    PriceProduct =
                        price,

                    DiscountProduct =
                        discount,

                    DateIn =
                        now,

                    UserIn =
                        userId,

                    IsActive =
                        true
                };

            transactionDetails.Add(detail);

            // Kurangi stock
            item.Product.Qty -= item.Qty;
        }

        var buyerTransaction =
            new TrBuyerTransaction
            {
                IdBuyerTransaction =
                    transactionId,

                IdUser =
                    userId,

                IdPayment =
                    dto.IdPayment,

                FinalPrice =
                    finalPrice,

                DateIn =
                    now,

                UserIn =
                    userId,

                IsActive =
                    true
            };

        _context.TrBuyerTransactions.Add(
            buyerTransaction);

        _context.TrBuyerTransactionDetails.AddRange(
            transactionDetails);

        // Nonaktifkan cart setelah checkout
        foreach (var cart in cartItems)
        {
            cart.IsActive = false;
            cart.DateUp = now;
            cart.UserUp = userId;
        }

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return new TransactionDto
        {
            IdBuyerTransaction =
                transactionId,

            Payment =
                payment.PaymentName,

            FinalPrice =
                finalPrice,

            Details =
                transactionDetails
                    .Select(x => new TransactionDetailDto
                    {
                        IdProduct =
                            x.IdProduct,

                        Qty =
                            x.Qty,

                        PriceProduct =
                            x.PriceProduct,

                        DiscountProduct =
                            x.DiscountProduct,

                        Subtotal =
                            Math.Max(
                                0,
                                x.PriceProduct -
                                x.DiscountProduct)
                            * x.Qty,

                        ProductName =
                            cartItems
                                .First(c =>
                                    c.IdProduct ==
                                    x.IdProduct)
                                .Product
                                .ProductName
                    })
                    .ToList()
        };
    }
    catch
    {
        await transaction.RollbackAsync();

        throw;
    }
}
}