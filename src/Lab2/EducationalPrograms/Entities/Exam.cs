using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class Exam : ISubjectTest
{
    public Exam(Point score)
    {
        Points = score;
        Grades = new Dictionary<Point, string>
        {
            { new Point(90), "A" },
            { new Point(84), "B" },
            { new Point(74), "C" },
            { new Point(68), "D" },
            { new Point(60), "E" },
            { new Point(0), "F" },
        };
    }

    public Point Points { get; }

    public IReadOnlyDictionary<Point, string> Grades { get; }

    public ISubjectTest Clone()
    {
        return new Exam(Points);
    }
}
