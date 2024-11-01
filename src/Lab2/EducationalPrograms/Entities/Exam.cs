using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class Exam : ISubjectTest
{
    public Exam(Score score)
    {
        Scores = score;
        Grades = new Dictionary<Score, string>
        {
            { new Score(90), "A" },
            { new Score(84), "B" },
            { new Score(74), "C" },
            { new Score(68), "D" },
            { new Score(60), "E" },
            { new Score(0), "F" },
        };
    }

    public Score Scores { get; }

    public IReadOnlyDictionary<Score, string> Grades { get; }

    public ISubjectTest Clone()
    {
        return new Exam(Scores);
    }
}
