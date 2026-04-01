using Staxs.Wallet.Application.DTOs.Payment;

namespace Staxs.Wallet.Application.Services;

public interface IPaymentService
{
    Task<SendMoneyResponse> SendMoneyAsync(Guid senderId, SendMoneyRequest request);
    Task<List<PaymentHistoryItem>> GetPaymentHistoryAsync(Guid userId);
}