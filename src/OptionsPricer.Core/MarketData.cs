namespace OptionsPricer.Core;

public readonly record struct MarketData(
    double Spot, double Rate, double DividendYield, double Volatility, DateOnly ValuationDate)
{
    /// <summary>
    /// Time from <see cref="ValuationDate"/> to <paramref name="expiry"/> in years, using a 365-day year.
    /// Negative when the expiry is before the valuation date.
    /// </summary>
    public double YearsTo(DateOnly expiry) => (expiry.DayNumber - ValuationDate.DayNumber) / 365.0;
}
