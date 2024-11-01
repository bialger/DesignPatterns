using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface IScored : IUnique
{
    string AuthorName { get; }

    string Name { get; }

    string Description { get; }

    Identifier? ParentId { get; }

    Score Score { get; }

    string Criteria { get; }

    bool TryChangeName(string newName, User user);

    bool TryChangeDescription(string newDescription, User user);

    bool TryChangeCriteria(string newCriteria, User user);

    IScored Clone();
}
