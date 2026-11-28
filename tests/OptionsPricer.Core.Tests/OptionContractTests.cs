namespace OptionsPricer.Core.Tests;

public class OptionContractTests
{
    private static readonly DateOnly Expiry = new(2027, 1, 15);

    [Fact]
    public void Keeps_the_values_it_was_given()
    {
        var c = new OptionContract(OptionType.Put, ExerciseStyle.American, 95.5, Expiry, "AAPL");

        Assert.Equal(OptionType.Put, c.Type);
        Assert.Equal(ExerciseStyle.American, c.Style);
        Assert.Equal(95.5, c.Strike);
        Assert.Equal(Expiry, c.Expiry);
        Assert.Equal("AAPL", c.Symbol);
    }

    [Fact]
    public void Symbol_is_optional()
    {
        var c = new OptionContract(OptionType.Call, ExerciseStyle.European, 100, Expiry);
        Assert.Null(c.Symbol);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Invalid_strike_throws(double strike)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new OptionContract(OptionType.Call, ExerciseStyle.European, strike, Expiry));
        Assert.Equal("Strike", ex.ParamName);
    }

    [Fact]
    public void With_rechecks_the_strike()
    {
        var c = new OptionContract(OptionType.Call, ExerciseStyle.European, 100, Expiry);

        Assert.Equal(105, (c with { Strike = 105 }).Strike);
        Assert.Throws<ArgumentOutOfRangeException>(() => c with { Strike = -1 });
    }

    [Fact]
    public void Contracts_with_the_same_values_are_equal()
    {
        var a = new OptionContract(OptionType.Call, ExerciseStyle.European, 100, Expiry, "AAPL");
        var b = new OptionContract(OptionType.Call, ExerciseStyle.European, 100, Expiry, "AAPL");

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual(a, b with { Symbol = null });
    }
}
