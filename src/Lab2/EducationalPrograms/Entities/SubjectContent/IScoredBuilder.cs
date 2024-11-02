using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;

public interface IScoredBuilder
{
    IScoredBuilder SetAuthor(User author);

    IScoredBuilder SetName(string name);

    IScoredBuilder SetDescription(string description);

    IScoredBuilder SetScore(Score score);

    IScoredBuilder SetCriteria(string criteria);

    IScored Build();
}
