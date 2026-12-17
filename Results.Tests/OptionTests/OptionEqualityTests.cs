using ResultAndOption.Options;

namespace Results.Tests.OptionTests;

public class OptionEqualityTests
{
    [Fact]
    public void Default_Option_Equals_None()
    {
        Option<string> empty = default;
        Option<string> none = Option<string>.None();

        Assert.True(empty.Equals(none));
        Assert.True(empty == none);
        Assert.Equal(none.GetHashCode(), empty.GetHashCode());
    }

    [Fact]
    public void Null_Holding_Option_Equals_None()
    {
        Option<string> holdingNull = Option<string>.Some(null!);
        Option<string> none = Option<string>.None();

        Assert.True(holdingNull.IsNone());
        Assert.True(holdingNull.Equals(none));
        Assert.True(holdingNull == none);
        Assert.Equal(none.GetHashCode(), holdingNull.GetHashCode());
    }

    [Fact]
    public void HashSet_Of_Empty_Options_Has_Single_Entry()
    {
        HashSet<Option<string>> set = new()
        {
            default,
            Option<string>.None(),
            Option<string>.Some(null!)
        };

        Assert.Single(set);
    }

    [Fact]
    public void Dictionary_Stored_With_Default_Is_Found_By_None()
    {
        Dictionary<Option<string>, int> dictionary = new()
        {
            [default] = 42
        };

        Assert.True(dictionary.TryGetValue(Option<string>.None(), out int value));
        Assert.Equal(42, value);
    }

    [Fact]
    public void Some_Options_With_Same_Value_Are_Equal()
    {
        Option<string> first = Option<string>.Some("a");
        Option<string> second = Option<string>.Some("a");

        Assert.True(first.Equals(second));
        Assert.True(first == second);
        Assert.False(first != second);
        Assert.Equal(second.GetHashCode(), first.GetHashCode());
    }

    [Fact]
    public void Some_Options_With_Different_Values_Are_Not_Equal()
    {
        Option<string> first = Option<string>.Some("a");
        Option<string> second = Option<string>.Some("b");

        Assert.False(first.Equals(second));
        Assert.False(first == second);
        Assert.True(first != second);
    }

    [Fact]
    public void Some_Option_Is_Not_Equal_To_None()
    {
        Option<int> some = Option<int>.Some(5);
        Option<int> none = Option<int>.None();

        Assert.False(some.Equals(none));
        Assert.False(some == none);
        Assert.True(some != none);
    }
}
