namespace TradeValidatorCore.Model;

public sealed record Trade(
    string Id,
    string Portfolio,
    decimal Quantity,
    decimal Price);

public sealed record ValidationResult(
    bool IsValid,
    string? ErrorMessage);

public sealed record TradeProcessResult(
    string TradeId,
    bool IsAccepted,
    string? ErrorMessage);


