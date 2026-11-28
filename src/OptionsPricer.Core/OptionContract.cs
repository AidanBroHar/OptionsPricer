using CsvHelper;

namespace OptionsPricer.Core;

[CsvRecord]
public sealed partial record OptionContract
{
    public required string Id { get; init; }
    public required OptionType Type { get; init; }
    public required double Spot { get; init; }
    public required double Strike { get; init; }
    public required double Rate { get; init; }
    public required double Volatility { get; init; }
    [CsvColumn("expiry_years")]
    public required double ExpiryYears { get; init; }
}

