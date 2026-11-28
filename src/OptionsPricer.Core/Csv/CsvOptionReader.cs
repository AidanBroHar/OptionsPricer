namespace OptionsPricer.Core.Csv;

/// <summary>
/// Placeholder: CSV import is being redesigned for the option chain format
/// (type, strike, expiry, bid, ask, spot) and is not implemented yet.
/// </summary>
public static class CsvOptionReader
{
    public static IReadOnlyList<OptionContract> Read(TextReader reader) =>
        throw new NotImplementedException("CSV import is not implemented yet.");

    public static IReadOnlyList<OptionContract> Read(string filePath) =>
        throw new NotImplementedException("CSV import is not implemented yet.");
}
