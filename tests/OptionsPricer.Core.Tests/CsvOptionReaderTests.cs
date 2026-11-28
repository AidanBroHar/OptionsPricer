using OptionsPricer.Core;
using OptionsPricer.Core.Csv;

namespace OptionsPricer.Core.Tests;

public class CsvOptionReaderTests
{
    private const string Header = "id,type,spot,strike,rate,volatility,expiry_years";

    private static IReadOnlyList<OptionContract> ReadText(string csv) =>
        CsvOptionReader.Read(new StringReader(csv));

    [Fact]
    public void Reads_every_column()
    {
        var rows = ReadText($"{Header}\nAAPL-C-200,call,195.5,200,0.045,0.28,0.25\n");

        var row = Assert.Single(rows);
        Assert.Equal(new OptionContract
        {
            Id = "AAPL-C-200",
            Type = OptionType.Call,
            Spot = 195.5,
            Strike = 200,
            Rate = 0.045,
            Volatility = 0.28,
            ExpiryYears = 0.25,
        }, row);
    }

    [Theory]
    [InlineData("call", OptionType.Call)]
    [InlineData("CALL", OptionType.Call)]
    [InlineData("Put", OptionType.Put)]
    [InlineData("put", OptionType.Put)]
    public void Option_type_ignores_case(string text, OptionType expected)
    {
        var row = Assert.Single(ReadText($"{Header}\nX,{text},100,100,0.05,0.2,1\n"));
        Assert.Equal(expected, row.Type);
    }

    [Fact]
    public void Columns_can_be_in_any_order()
    {
        var row = Assert.Single(ReadText("expiry_years,strike,id,type,volatility,rate,spot\n1,110,X,put,0.2,0.05,100\n"));

        Assert.Equal(110, row.Strike);
        Assert.Equal(100, row.Spot);
        Assert.Equal(1, row.ExpiryYears);
    }

    [Fact]
    public void Header_only_gives_no_rows()
    {
        Assert.Empty(ReadText($"{Header}\n"));
    }

    [Fact]
    public void Missing_column_throws()
    {
        var ex = Assert.Throws<KeyNotFoundException>(
            () => ReadText("id,type,spot,strike,rate,volatility\nX,call,100,100,0.05,0.2\n"));
        Assert.Contains("expiry_years", ex.Message);
    }

    [Fact]
    public void Non_numeric_value_throws()
    {
        var ex = Assert.Throws<CsvHelper.CsvFormatException>(() => ReadText($"{Header}\nX,call,abc,100,0.05,0.2,1\n"));
        Assert.Contains("'abc'", ex.Message);
    }

    [Fact]
    public void Unknown_option_type_throws()
    {
        var ex = Assert.Throws<CsvHelper.CsvFormatException>(() => ReadText($"{Header}\nX,straddle,100,100,0.05,0.2,1\n"));
        Assert.Contains("'straddle'", ex.Message);
    }

    [Fact]
    public void Reads_from_file()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, $"{Header}\nA,call,100,100,0.05,0.2,1\nB,put,100,90,0.05,0.3,0.5\n");

            var rows = CsvOptionReader.Read(path);

            Assert.Equal(["A", "B"], rows.Select(r => r.Id));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
