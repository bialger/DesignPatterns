namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public interface INamed
{
    string Name { get; }

    bool TryChangeName(string newName, User user);
}
