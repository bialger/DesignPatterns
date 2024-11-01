using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class EducationalProgram : IUnique, IAuthored
{
    private readonly User _author;

    public EducationalProgram(
        Identifier id,
        User author,
        string name,
        User supervisor,
        IReadOnlyDictionary<Subject, int> subjectsPerSemesters)
    {
        Id = id;
        _author = author;
        Name = name;
        Supervisor = supervisor;
        SubjectsPerSemesters = subjectsPerSemesters;
    }

    public Identifier Id { get; }

    public string Name { get; }

    public string AuthorName => _author.Name;

    public User Supervisor { get; }

    public IReadOnlyDictionary<Subject, int> SubjectsPerSemesters { get; }
}
