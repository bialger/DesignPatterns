namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;

public interface INotScoredBuilder
{
    INotScoredBuilder SetAuthor(User author);

    INotScoredBuilder SetName(string name);

    INotScoredBuilder SetDescription(string description);

    INotScoredBuilder SetContent(string content);

    INotScored Build();
}