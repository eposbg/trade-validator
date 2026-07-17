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
        ArgumentException.ThrowIfNullOrEmpty(nameof(validator));
    }

    public async Task<IReadOnlyList<TradeProcessResult>> ProcessAsync(
        IEnumerable<Trade> trades,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(trades);

        var indexedTrades = trades.Select((trade, index) => new { Trade = trade, Index = index }).ToList();

        var duplicatedTrades = new Dictionary<int, TradeProcessResult>();
        var needValidation = new ConcurrentDictionary<int, TradeProcessResult>();

        //var indexedTrades = trades.Select((trade,index)=> new TradeProcessResult())
        var uniqueTrades = new HashSet<string>();
        foreach (var inxTrade in indexedTrades)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!uniqueTrades.Add(inxTrade.Trade.Id))
            {
                duplicatedTrades.TryAdd(inxTrade.Index, new TradeProcessResult(inxTrade.Trade.Id, false, "Duplicate trade ID"));
                continue;
            }

            needValidation.TryAdd(inxTrade.Index, new TradeProcessResult(inxTrade.Trade.Id, false, string.Empty));
        }

        var options = new ParallelOptions()
        {
            MaxDegreeOfParallelism = 4,
            CancellationToken = cancellationToken
        };

        await Parallel.ForEachAsync(needValidation, options, async (trade, token) =>
        {
            var tradeToValidate = indexedTrades[trade.Key].Trade;
            try
            {
                var result = await _validator.ValidateAsync(tradeToValidate, token);
                needValidation[trade.Key] = new TradeProcessResult(trade.Value.TradeId, result.IsValid, result.ErrorMessage);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception)
            {
                needValidation[trade.Key] = new TradeProcessResult(trade.Value.TradeId, false, "Validation Exception");

            }
        });

        return duplicatedTrades.Union(needValidation).OrderBy(x => x.Key).Select(x => x.Value).ToList();
    }

}