using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class User : IUnique
{
    public User(string name, IdentifierGenerator generator)
    {
        Name = name;
        Id = generator.NewId();
    }

    public Identifier Id { get; }

    public string Name { get; }
}
