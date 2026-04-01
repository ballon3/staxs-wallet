namespace Staxs.Wallet.Application.DTOs.Dashboard;

public class DashboardResponse
{
    public required List<BalanceDto> Balances { get; set; }
    public required Dictionary<string, decimal> Rates { get; set; }
    public required List<PriceHistoryDto> PriceHistory { get; set; }
    public required List<RecentTransactionDto> RecentTransactions { get; set; }
}

public class BalanceDto
{
    public required string Currency { get; set; }
    public decimal Balance { get; set; }
}

public class PriceHistoryDto
{
    public required string Date { get; set; }
    public decimal Usd { get; set; }
    public decimal Eur { get; set; }
}

public class RecentTransactionDto
{
    public Guid Id { get; set; }
    public required string Type { get; set; }
    public required string Status { get; set; }
    public required string Currency { get; set; }
    public decimal Amount { get; set; }
    public required string Direction { get; set; }
    public required string Description { get; set; }
    public string? CounterpartyUsername { get; set; }
    public DateTime CreatedAt { get; set; }
}