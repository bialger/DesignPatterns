namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

public class Exam : ISubjectTest
{
    private readonly Score _validScore = new Score(100);

    private readonly Score _examScore;

    public Exam(Score score)
    {
        _examScore = score;
    }

    public bool CanBePassed(Score score)
    {
        return score.Value + _examScore.Value == _validScore.Value;
    }
}
