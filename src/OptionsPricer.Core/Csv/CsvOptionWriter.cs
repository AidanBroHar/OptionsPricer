using CsvHelper;

namespace OptionsPricer.Core.Csv;

public static class CsvOptionWriter
{
    public static void Write(TextWriter writer, IEnumerable<OptionContract> contracts)
    {
        using var csv = CsvWriter.Create(writer, leaveOpen: true);
        csv.WriteHeader("id", "type", "spot", "strike", "rate", "volatility", "expiry_years");

        foreach (var c in contracts)
        {
            csv.WriteField(c.Id);
            csv.WriteField(c.Type == OptionType.Call ? "call" : "put");
            csv.WriteField(c.Spot);
            csv.WriteField(c.Strike);
            csv.WriteField(c.Rate);
            csv.WriteField(c.Volatility);
            csv.WriteField(c.ExpiryYears);
            csv.EndRecord();
        }
    }

    public static void Write(string filePath, IEnumerable<OptionContract> contracts)
    {
        using var writer = new StreamWriter(filePath);
        Write(writer, contracts);
    }
}
