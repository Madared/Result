using Results.Tests.ErrorTests.TestErrors;

namespace Results.Tests.ErrorTests;

public class TraceableCustomErrorTests
{
    [Fact]
    public void Caller_Info_Points_To_Derived_Error_Construction_Site()
    {
        // The construction below MUST stay on exactly line 11; the test asserts that line number.
        var error = new TestTraceableError("boom");
        Assert.EndsWith("TraceableCustomErrorTests.cs", error.FileName);
        Assert.DoesNotContain("ResultAndOption", error.FileName);
        Assert.Equal(11, error.LineNumber);
        Assert.Equal(nameof(Caller_Info_Points_To_Derived_Error_Construction_Site), error.MethodName);
    }
}
