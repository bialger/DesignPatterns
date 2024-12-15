namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

public class Pass : ISubjectTest
{
    private readonly Score _minScores;

    public Pass(Score minScores)
    {
        _minScores = minScores;
    }

    public bool CanBePassed(Score score)
    {
        return score.Value >= _minScores.Value;
    }
}
