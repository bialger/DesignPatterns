using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;

public interface IScored : IUnique
{
    string AuthorName { get; }

    string Name { get; }

    string Description { get; }

    Identifier? ParentId { get; }

    Score Score { get; }

    string Criteria { get; }

    ChangeResult TryChangeName(string newName, User user);

    ChangeResult TryChangeDescription(string newDescription, User user);

    ChangeResult TryChangeCriteria(string newCriteria, User user);

    IScoredBuilder Direct(IdentifierGenerator generator);
}
