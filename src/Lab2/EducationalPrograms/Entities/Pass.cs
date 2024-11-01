using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class Pass : ISubjectTest
{
    public Pass(Score minScores)
    {
        Scores = new Score(0);
        Grades = new Dictionary<Score, string>
        {
            { minScores, "Pass" },
            { new Score(0), "Fail" },
        };
    }

    public Score Scores { get; }

    public IReadOnlyDictionary<Score, string> Grades { get; }

    public ISubjectTest Clone()
    {
        return new Pass(Grades.Keys.First());
    }
}
