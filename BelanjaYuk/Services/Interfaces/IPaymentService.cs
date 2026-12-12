using BelanjaYuk.DTOs.Payment;

namespace BelanjaYuk.Services.Interfaces;

public interface IPaymentService
{
    Task<List<PaymentDto>> GetPaymentsAsync();
}