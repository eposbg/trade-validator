using System.Collections.Concurrent;
using TradeValidatorCore.Abstractions;
using TradeValidatorCore.Model;

namespace TradeValidatorCore;

public sealed class TradeBatchProcessor
{
    private readonly ITradeValidator _validator;

    public TradeBatchProcessor(ITradeValidator validator)
    {
        _validator = validator;
    }

    public async Task<IReadOnlyList<TradeProcessResult>> ProcessAsync(
        IEnumerable<Trade> trades,
        CancellationToken cancellationToken)
    {
        var results = new ConcurrentBag<TradeProcessResult>();
        var options = new ParallelOptions()
        {
            MaxDegreeOfParallelism = 4,
            CancellationToken = cancellationToken
        };
        await Parallel.ForEachAsync(trades, options, async (trade, token) =>
        {
            options.CancellationToken.ThrowIfCancellationRequested();
            if(results.Any(x=>x.TradeId == trade.Id))
            {
              results.Add(new TradeProcessResult(trade.Id, false, "Duplicate trade ID"));  
            }
            else
            {
                var result = await _validator.ValidateAsync(trade, token);
                results.Add(new TradeProcessResult(trade.Id, result.IsValid, result.ErrorMessage));
            }
        });

        return results.ToList();
    }

}