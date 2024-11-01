using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface ISubjectTest
{
    Score Scores { get; }

    IReadOnlyDictionary<Score, string> Grades { get; }

    ISubjectTest Clone();
}
