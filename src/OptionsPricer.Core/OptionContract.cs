namespace OptionsPricer.Core;

public readonly record struct OptionContract(
    OptionType Type, ExerciseStyle Style, double Strike, DateOnly Expiry);
