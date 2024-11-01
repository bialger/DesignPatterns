using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface INotScored : IUnique
{
    string AuthorName { get; }

    string Name { get; }

    string Description { get; }

    Identifier? ParentId { get; }

    string Content { get; }

    bool TryChangeName(string newName, User user);

    bool TryChangeDescription(string newDescription, User user);

    bool TryChangeContent(string newContent, User user);

    INotScored Clone();
}
