using CsvHelper;

namespace OptionsPricer.Core.Csv;

public static class CsvOptionReader
{
    public static IReadOnlyList<OptionContract> Read(TextReader reader)
    {
        using var csv = CsvReader.Create(reader, leaveOpen: true);
        return csv.GetRecords<OptionContract>().ToList();
    }


    public static IReadOnlyList<OptionContract> Read(string filePath)
    {
        using var reader = new StreamReader(filePath);
        return Read(reader);
    }

}