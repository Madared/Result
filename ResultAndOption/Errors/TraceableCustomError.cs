using System.Diagnostics;

namespace ResultAndOption.Errors;

/// <summary>
/// A traceable custom error with functionality similar to exceptions
/// </summary>
public abstract record TraceableCustomError : CustomError
{
    /// <inheritdoc cref="CustomError.Message"/>
    public override string Message { get; }
    /// <summary>
    /// The Line number where the Error was created
    /// </summary>
    public int LineNumber { get; }
    /// <summary>
    /// The File name where the error was created
    /// </summary>
    public string FileName { get; }
    /// <summary>
    /// The method name where the error was created
    /// </summary>
    public string MethodName { get; }
    /// <summary>
    /// The stack trace at the moment the error was created
    /// </summary>
    public StackTrace StackTrace { get; }

    /// <summary>
    /// Private constructor which automatically populates the information fields of the traceable error
    /// from the captured stack trace.
    /// </summary>
    private TraceableCustomError()
    {
        Message = "";
        StackTrace = new StackTrace(true);
        var (fileName, lineNumber, methodName) = ResolveCallerInfo(StackTrace);
        FileName = fileName;
        LineNumber = lineNumber;
        MethodName = methodName;
    }

    private static (string FileName, int LineNumber, string MethodName) ResolveCallerInfo(StackTrace stackTrace)
    {
        var libraryAssembly = typeof(TraceableCustomError).Assembly;
        foreach (var frame in stackTrace.GetFrames())
        {
            var method = frame.GetMethod();
            if (method is null || method.IsConstructor) continue;
            if (method.DeclaringType?.Assembly == libraryAssembly) continue;
            return (frame.GetFileName() ?? "", frame.GetFileLineNumber(), method.Name);
        }
        return ("", 0, "");
    }

    /// <summary>
    /// Traceable error constructor
    /// </summary>
    /// <param name="message"></param>
    public TraceableCustomError(string message) : this()
    {
        Message = message;
    }
}
