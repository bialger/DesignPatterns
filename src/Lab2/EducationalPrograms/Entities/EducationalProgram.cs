namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class EducationalProgram : IUnique, IAuthored
{
    private readonly User _author;

    public EducationalProgram(
        User author,
        string name,
        User supervisor,
        IReadOnlyDictionary<Subject, int> subjectsPerSemesters)
    {
        _author = author;
        Name = name;
        Supervisor = supervisor;
        SubjectsperSemesters = subjectsPerSemesters;
        Id = Guid.NewGuid();
    }

    public Guid Id { get; }

    public string Name { get; }

    public string AuthorName => _author.Name;

    public User Supervisor { get; }

    public IReadOnlyDictionary<Subject, int> SubjectsperSemesters { get; }
}
