using BelanjaYuk.Data;
using BelanjaYuk.DTOs.Payment;
using BelanjaYuk.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _context;

    public PaymentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PaymentDto>>
        GetPaymentsAsync()
    {
        return await _context.LtPayments
            .Where(x => x.IsActive)
            .OrderBy(x => x.PaymentName)
            .Select(x => new PaymentDto
            {
                IdPayment = x.IdPayment,
                PaymentName = x.PaymentName
            })
            .ToListAsync();
    }
}