using TradeValidatorCore;
using TradeValidatorCore.Abstractions;
using TradeValidatorCore.Model;

namespace TradeValidatorCoreTests;

public class TradeProcessorTests
{
    [Fact]
    public async Task TestTradeValidator()
    {
        // Arrange
        Trade[] batch =
        [
            new Trade("T1", "POWER", 100, 51.20m),
            new Trade("T2", "GAS", -50, 28.40m),
            new Trade("T1", "POWER", 20, 52.00m)
        ];

        ITradeValidator validator = new TradeValidator();
        var tradeBatchProcessor = new TradeBatchProcessor(validator);
        var cts = new CancellationTokenSource();
        // Act
        var result = await tradeBatchProcessor.ProcessAsync(batch, cts.Token);
        
        Assert.Equal(3, result.Count);
        Assert.False(result[1].IsAccepted);
        Assert.False(result[2].IsAccepted);
    }
}