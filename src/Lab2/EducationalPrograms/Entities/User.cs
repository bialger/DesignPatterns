namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class User : IUnique
{
    public User(string name)
    {
        Name = name;
        Id = Guid.NewGuid();
    }

    public Guid Id { get; }

    public string Name { get; }
}
