using CsvHelper;

namespace OptionsPricer.Core.Csv;

public static class CsvOptionWriter
{
    public static void Write(TextWriter writer, IEnumerable<PricedOption> rows)
    {
        using var csv = CsvWriter.Create(writer, leaveOpen: true);
        csv.WriteHeader("id", "type", "spot", "strike", "rate", "volatility", "expiry_years", "price", "delta");

        foreach (var (c, price, delta) in rows)
        {
            csv.WriteField(c.Id);
            csv.WriteField(c.Type == OptionType.Call ? "call" : "put");
            csv.WriteField(c.Spot);
            csv.WriteField(c.Strike);
            csv.WriteField(c.Rate);
            csv.WriteField(c.Volatility);
            csv.WriteField(c.ExpiryYears);
            csv.WriteField(Math.Round(price, 6));
            csv.WriteField(Math.Round(delta, 6));
        }

    }

}