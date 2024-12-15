using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;

public abstract record SubjectBuildResult
{
    private SubjectBuildResult() { }

    public sealed record Success(Subject NewSubject) : SubjectBuildResult;

    public sealed record NotMaxScoreFailure() : SubjectBuildResult;
}