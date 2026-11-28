using OptionsPricer.Core;
using OptionsPricer.Core.Csv;

namespace OptionsPricer.Core.Tests;

public class CsvOptionWriterTests
{
    private static readonly OptionContract Call = new()
    {
        Id = "AAPL-C-200", Type = OptionType.Call, Spot = 195.5, Strike = 200, Rate = 0.045, Volatility = 0.28, ExpiryYears = 0.25,
    };

    private static readonly OptionContract Put = new()
    {
        Id = "SPX-P-5800", Type = OptionType.Put, Spot = 5950, Strike = 5800, Rate = 0.045, Volatility = 0.18, ExpiryYears = 0.5,
    };

    private static string[] WriteLines(IEnumerable<OptionContract> contracts)
    {
        var sw = new StringWriter();
        CsvOptionWriter.Write(sw, contracts);
        return sw.ToString().Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
    }

    [Fact]
    public void Writes_header_then_one_line_per_contract()
    {
        var lines = WriteLines([Call, Put]);

        Assert.Equal(
        [
            "id,type,spot,strike,rate,volatility,expiry_years",
            "AAPL-C-200,call,195.5,200,0.045,0.28,0.25",
            "SPX-P-5800,put,5950,5800,0.045,0.18,0.5",
        ], lines);
    }

    [Fact]
    public void Empty_input_writes_only_the_header()
    {
        Assert.Equal(["id,type,spot,strike,rate,volatility,expiry_years"], WriteLines([]));
    }

    [Fact]
    public void Quotes_ids_containing_commas()
    {
        var lines = WriteLines([Call with { Id = "odd,id" }]);
        Assert.StartsWith("\"odd,id\",call,", lines[1]);
    }

    [Fact]
    public void Leaves_the_caller_writer_open()
    {
        var sw = new StringWriter();
        CsvOptionWriter.Write(sw, [Call]);

        sw.Write("still open"); // would throw ObjectDisposedException if closed
        Assert.EndsWith("still open", sw.ToString());
    }

    [Fact]
    public void Round_trips_through_the_reader()
    {
        OptionContract[] original = [Call, Put, Call with { Id = "odd,id", Spot = 0.1 + 0.2 }];

        var sw = new StringWriter();
        CsvOptionWriter.Write(sw, original);
        var readBack = CsvOptionReader.Read(new StringReader(sw.ToString()));

        Assert.Equal(original, readBack);
    }

    [Fact]
    public void Round_trips_through_a_file()
    {
        var path = Path.GetTempFileName();
        try
        {
            CsvOptionWriter.Write(path, [Call, Put]);
            Assert.Equal([Call, Put], CsvOptionReader.Read(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
