using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;

public interface INotScored : IUnique
{
    string AuthorName { get; }

    string Name { get; }

    string Description { get; }

    Identifier? ParentId { get; }

    string Content { get; }

    ChangeResult TryChangeName(string newName, User user);

    ChangeResult TryChangeDescription(string newDescription, User user);

    ChangeResult TryChangeContent(string newContent, User user);

    INotScoredBuilder Direct(IdentifierGenerator generator);
}
