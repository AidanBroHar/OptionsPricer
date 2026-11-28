namespace OptionsPricer.Core;

/// <summary>What the option is. It never changes.</summary>
/// <param name="Type">Call or put.</param>
/// <param name="Style">European or American exercise.</param>
/// <param name="Strike">Strike price in dollars, greater than 0.</param>
/// <param name="Expiry">Expiry date. It must not be before the valuation date, which <see cref="MarketData.YearsTo"/> checks.</param>
/// <param name="Symbol">Optional underlying symbol, e.g. "AAPL", used for output.</param>
public readonly record struct OptionContract(
    OptionType Type, ExerciseStyle Style, double Strike, DateOnly Expiry, string? Symbol = null)
{
    public double Strike { get; init => field = Require.Positive(value, nameof(Strike)); } = Require.Positive(Strike, nameof(Strike));
}
