namespace OptionsPricer.Core;

/// <summary>
/// The value of an option at expiry for a given spot price.
/// European and American options have the same payoff; exercise style only matters to the pricers.
/// </summary>
public static class Payoff
{
    public static double Calculate(OptionContract contract, double spot)
    {
        Require.NonNegative(spot, nameof(spot));

        return contract.Type switch
        {
            OptionType.Call => Call(contract.Strike, spot),
            OptionType.Put => Put(contract.Strike, spot),
            _ => throw new ArgumentOutOfRangeException(nameof(contract), contract.Type, "Unknown option type."),
        };
    }

    private static double Call(double strike, double spot) => Math.Max(spot - strike, 0);

    private static double Put(double strike, double spot) => Math.Max(strike - spot, 0);
}
