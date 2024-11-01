using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class LabWork : IScored
{
    private readonly User _author;

    public LabWork(User author, string name, string description, Guid? parentId, Point score, string criteria)
    {
        _author = author;
        Name = name;
        Description = description;
        ParentId = parentId;
        Score = score;
        Criteria = criteria;
        Id = Guid.NewGuid();
    }

    public Guid Id { get; }

    public string AuthorName => _author.Name;

    public string Name { get; private set; }

    public string Description { get; private set; }

    public Guid? ParentId { get; }

    public Point Score { get; }

    public string Criteria { get; private set; }

    public bool TryChangeName(string newName, User user)
    {
        if (user.Id != _author.Id) return false;

        Name = newName;
        return true;
    }

    public bool TryChangeDescription(string newDescription, User user)
    {
        if (user.Id != _author.Id) return false;

        Description = newDescription;
        return true;
    }

    public bool TryChangeCriteria(string newCriteria, User user)
    {
        if (user.Id != _author.Id) return false;

        Criteria = newCriteria;
        return true;
    }

    IScored IScored.Clone()
    {
        return Clone();
    }

    public LabWork Clone()
    {
        return new LabWork(_author, Name, Description, Id, Score, Criteria);
    }
}