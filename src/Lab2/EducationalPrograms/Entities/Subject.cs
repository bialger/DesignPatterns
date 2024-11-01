namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class Subject : IUnique, INamed, IAuthored, IParented, IEquatable<Subject>
{
    private readonly User _author;

    public Subject(
        User author,
        Guid? parentId,
        string name,
        ISubjectTest endTest,
        IEnumerable<IScored> scoredWorks,
        IEnumerable<INotScored> materials)
    {
        _author = author;
        ParentId = parentId;
        Name = name;
        EndTest = endTest;
        ScoredWorks = scoredWorks;
        Materials = materials;
        Id = Guid.NewGuid();
    }

    public Guid Id { get; }

    public Guid? ParentId { get; }

    public string Name { get; private set; }

    public string AuthorName => _author.Name;

    public ISubjectTest EndTest { get; }

    public IEnumerable<IScored> ScoredWorks { get; }

    public IEnumerable<INotScored> Materials { get; }

    public bool TryChangeName(string newName, User user)
    {
        if (user.Id != _author.Id) return false;

        Name = newName;
        return true;
    }

    public Subject Clone()
    {
        IEnumerable<IScored> newScoredWorks = ScoredWorks.Select(work => work.Clone());
        IEnumerable<INotScored> newMaterials = Materials.Select(material => material.Clone());
        return new Subject(_author, Id, Name, EndTest.Clone(), newScoredWorks, newMaterials);
    }

    public bool Equals(Subject? other)
    {
        return other is not null && Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj is Subject other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
