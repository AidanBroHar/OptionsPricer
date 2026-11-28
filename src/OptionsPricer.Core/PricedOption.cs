namespace OptionsPricer.Core;

public sealed record PricedOption(OptionContract Contract, double Price, double Delta);
