using ResultAndOption.Errors;
using ResultAndOption.Results;

namespace Results.Tests.ErrorTests;

public class MultipleCustomErrorsSnapshotTests
{
    [Fact]
    public void Message_Does_Not_Change_When_Live_ResultList_Errors_Are_Mutated()
    {
        ResultList<string> results = new();
        results.AddResult(Result<string>.Fail(new UnknownError()));
        MultipleCustomErrors aggregate = new(results.Errors);
        string messageBeforeMutation = aggregate.Message;

        results.AddResult(Result<string>.Fail(new UnknownError()));

        Assert.Equal(messageBeforeMutation, aggregate.Message);
    }

    [Fact]
    public void Message_Does_Not_Change_When_Source_List_Is_Mutated()
    {
        List<CustomError> errors = new() { new UnknownError() };
        MultipleCustomErrors aggregate = new(errors);
        string messageBeforeMutation = aggregate.Message;

        errors.Add(new UnknownError());

        Assert.Equal(messageBeforeMutation, aggregate.Message);
    }
}
