namespace OptionsPricer.Core.Csv;

/// <summary>
/// Placeholder: CSV export is being redesigned for the option chain format
/// and is not implemented yet.
/// </summary>
public static class CsvOptionWriter
{
    public static void Write(TextWriter writer, IEnumerable<OptionContract> contracts) =>
        throw new NotImplementedException("CSV export is not implemented yet.");

    public static void Write(string filePath, IEnumerable<OptionContract> contracts) =>
        throw new NotImplementedException("CSV export is not implemented yet.");
}
