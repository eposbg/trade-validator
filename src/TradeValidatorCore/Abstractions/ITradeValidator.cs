using TradeValidatorCore.Model;

namespace TradeValidatorCore.Abstractions;

public interface ITradeValidator
{
    Task<ValidationResult> ValidateAsync(
        Trade trade,
        CancellationToken cancellationToken);
}

public class TradeValidator() : ITradeValidator
{
    public Task<ValidationResult> ValidateAsync(Trade trade, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            cancellationToken.ThrowIfCancellationRequested();
        }

        if (trade.Price < 0)
        {
            return Task.FromResult(new ValidationResult(false, "The price cannot be less than 0"));
        }
        
        if (trade.Quantity < 0)
        {
            return Task.FromResult(new ValidationResult(false, "The quantity cannot be less than 0"));
        }

        return Task.FromResult(new ValidationResult(true, string.Empty));
    }
}
