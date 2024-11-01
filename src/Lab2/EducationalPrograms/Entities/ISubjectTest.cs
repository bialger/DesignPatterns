using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface ISubjectTest
{
    Point Points { get; }

    IReadOnlyDictionary<Point, string> Grades { get; }

    ISubjectTest Clone();
}
