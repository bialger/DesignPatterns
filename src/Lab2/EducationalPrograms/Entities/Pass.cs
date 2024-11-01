using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class Pass : ISubjectTest
{
    public Pass(Point minPoints)
    {
        Points = new Point(0);
        Grades = new Dictionary<Point, string>
        {
            { minPoints, "Pass" },
            { new Point(0), "Fail" },
        };
    }

    public Point Points { get; }

    public IReadOnlyDictionary<Point, string> Grades { get; }

    public ISubjectTest Clone()
    {
        return new Pass(Grades.Keys.First());
    }
}
