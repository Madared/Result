using ResultAndOption.Errors;

namespace Results.Tests.ErrorTests.TestErrors;

/// <summary>
/// Derived traceable error used to verify caller information resolution.
/// </summary>
public record TestTraceableError : TraceableCustomError
{
    /// <summary>
    /// Creates the test error with the given message.
    /// </summary>
    /// <param name="message">The error message.</param>
    public TestTraceableError(string message) : base(message)
    {
    }
}
