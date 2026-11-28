namespace OptionsPricer.Core;

/// <summary>The state of the market at one moment.</summary>
/// <param name="Spot">Price of the underlying in dollars, greater than 0.</param>
/// <param name="Rate">Risk-free rate as a decimal (0.05 = 5%).</param>
/// <param name="DividendYield">Dividend yield as a decimal, 0 or more.</param>
/// <param name="ValuationDate">"Today" for pricing.</param>
public readonly record struct MarketData(
    double Spot, double Rate, double DividendYield, DateOnly ValuationDate)
{
    public double Spot { get; init => field = Require.Positive(value, nameof(Spot)); } = Require.Positive(Spot, nameof(Spot));

    public double Rate { get; init => field = Require.Finite(value, nameof(Rate)); } = Require.Finite(Rate, nameof(Rate));

    public double DividendYield { get; init => field = Require.NonNegative(value, nameof(DividendYield)); } = Require.NonNegative(DividendYield, nameof(DividendYield));

    /// <summary>
    /// Time from <see cref="ValuationDate"/> to <paramref name="expiry"/> in years, using a 365-day year.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="expiry"/> is before <see cref="ValuationDate"/>.</exception>
    public double YearsTo(DateOnly expiry)
    {
        if (expiry < ValuationDate)
            throw new ArgumentOutOfRangeException(nameof(expiry), expiry, $"Expiry must not be before the valuation date ({ValuationDate:yyyy-MM-dd}).");

        return (expiry.DayNumber - ValuationDate.DayNumber) / 365.0;
    }
}
