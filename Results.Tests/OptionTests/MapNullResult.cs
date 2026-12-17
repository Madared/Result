using ResultAndOption.Options;
using ResultAndOption.Options.Extensions;

namespace Results.Tests.OptionTests;

public class MapNullResult
{
    [Fact]
    public void Sync_Map_With_Null_Result_Produces_None()
    {
        Option<string> some = Option<string>.Some("hello");

        Option<string> mapped = some.Map(_ => (string)null!);

        Assert.True(mapped.IsNone());
        Assert.True(mapped.Equals(Option<string>.None()));
    }
}
