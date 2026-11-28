namespace OptionsPricer.Core.Tests;

public class MarketDataTests
{
    private static readonly DateOnly Today = new(2026, 11, 28);
    private static readonly MarketData Market = new(Spot: 101.2, Rate: 0.045, DividendYield: 0.01, ValuationDate: Today);

    [Fact]
    public void Keeps_the_values_it_was_given()
    {
        Assert.Equal(101.2, Market.Spot);
        Assert.Equal(0.045, Market.Rate);
        Assert.Equal(0.01, Market.DividendYield);
        Assert.Equal(Today, Market.ValuationDate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Invalid_spot_throws(double spot)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new MarketData(spot, 0.045, 0, Today));
        Assert.Equal("Spot", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.005)]   // negative rates do happen
    [InlineData(0.2)]
    public void Any_finite_rate_is_allowed(double rate)
    {
        Assert.Equal(rate, new MarketData(100, rate, 0, Today).Rate);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Non_finite_rate_throws(double rate)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new MarketData(100, rate, 0, Today));
        Assert.Equal("Rate", ex.ParamName);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(double.NaN)]
    public void Invalid_dividend_yield_throws(double dividendYield)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new MarketData(100, 0.045, dividendYield, Today));
        Assert.Equal("DividendYield", ex.ParamName);
    }

    [Fact]
    public void Zero_dividend_yield_is_allowed()
    {
        Assert.Equal(0, new MarketData(100, 0.045, 0, Today).DividendYield);
    }

    [Fact]
    public void With_rechecks_the_values()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Market with { Spot = 0 });
        Assert.Throws<ArgumentOutOfRangeException>(() => Market with { Rate = double.NaN });
        Assert.Throws<ArgumentOutOfRangeException>(() => Market with { DividendYield = -1 });
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(365, 1)]
    [InlineData(730, 2)]
    [InlineData(73, 0.2)]
    public void YearsTo_uses_a_365_day_year(int days, double expectedYears)
    {
        Assert.Equal(expectedYears, Market.YearsTo(Today.AddDays(days)), 10);
    }

    [Fact]
    public void YearsTo_ignores_leap_days()
    {
        // 2028 is a leap year: 366 calendar days is slightly more than one year.
        var market = Market with { ValuationDate = new DateOnly(2028, 1, 1) };
        Assert.Equal(366 / 365.0, market.YearsTo(new DateOnly(2029, 1, 1)), 10);
    }

    [Fact]
    public void YearsTo_throws_when_expiry_is_before_valuation_date()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Market.YearsTo(Today.AddDays(-1)));
        Assert.Equal("expiry", ex.ParamName);
    }
}
