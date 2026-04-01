using Staxs.Wallet.Application.DTOs.Conversion;

namespace Staxs.Wallet.Application.Services;

public interface IConversionService
{
    Task<ConversionResponse> ConvertCurrencyAsync(Guid userId, ConversionRequest request);
    Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency);
}