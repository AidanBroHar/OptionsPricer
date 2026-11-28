namespace OptionsPricer.Core.Tests;

public class PayoffTests
{
    private const int Precision = 10;
    private static readonly DateOnly Expiry = new(2027, 1, 15);

    private static OptionContract Contract(OptionType type, double strike = 100, ExerciseStyle style = ExerciseStyle.European) =>
        new(type, style, strike, Expiry);

    [Theory]
    [InlineData(120, 20)]   // in the money
    [InlineData(101.2, 1.2)]
    [InlineData(100, 0)]    // at the money
    [InlineData(80, 0)]     // out of the money
    [InlineData(0, 0)]      // stock went to zero
    public void Call_pays_spot_minus_strike_or_zero(double spot, double expected)
    {
        Assert.Equal(expected, Payoff.Calculate(Contract(OptionType.Call), spot), Precision);
    }

    [Theory]
    [InlineData(80, 20)]    // in the money
    [InlineData(97.6, 2.4)]
    [InlineData(100, 0)]    // at the money
    [InlineData(120, 0)]    // out of the money
    [InlineData(0, 100)]    // stock went to zero: put pays the full strike
    public void Put_pays_strike_minus_spot_or_zero(double spot, double expected)
    {
        Assert.Equal(expected, Payoff.Calculate(Contract(OptionType.Put), spot), Precision);
    }

    [Theory]
    [InlineData(OptionType.Call, 120)]
    [InlineData(OptionType.Call, 80)]
    [InlineData(OptionType.Put, 120)]
    [InlineData(OptionType.Put, 80)]
    public void Exercise_style_does_not_change_the_payoff(OptionType type, double spot)
    {
        var european = Payoff.Calculate(Contract(type, style: ExerciseStyle.European), spot);
        var american = Payoff.Calculate(Contract(type, style: ExerciseStyle.American), spot);

        Assert.Equal(european, american);
    }

    [Fact]
    public void Call_minus_put_equals_spot_minus_strike()
    {
        // At expiry, a long call plus a short put on the same strike is worth S - K.
        foreach (var spot in new[] { 0.0, 50, 100, 150 })
        {
            var call = Payoff.Calculate(Contract(OptionType.Call), spot);
            var put = Payoff.Calculate(Contract(OptionType.Put), spot);
            Assert.Equal(spot - 100, call - put, Precision);
        }
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Invalid_spot_throws(double spot)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Payoff.Calculate(Contract(OptionType.Put), spot));
        Assert.Equal("spot", ex.ParamName);
    }

    [Fact]
    public void Unknown_option_type_throws()
    {
        var contract = Contract(OptionType.Call) with { Type = (OptionType)99 };
        Assert.Throws<ArgumentOutOfRangeException>(() => Payoff.Calculate(contract, 100));
    }
}
