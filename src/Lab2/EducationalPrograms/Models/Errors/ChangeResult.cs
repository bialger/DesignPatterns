namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;

public abstract record ChangeResult
{
    private ChangeResult() { }

    public sealed record Success() : ChangeResult;

    public sealed record NotAuthorFailure() : ChangeResult;
}
