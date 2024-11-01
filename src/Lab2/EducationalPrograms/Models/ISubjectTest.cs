namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

public interface ISubjectTest
{
    Score Scores { get; }

    IReadOnlyDictionary<Score, string> Grades { get; }
}
