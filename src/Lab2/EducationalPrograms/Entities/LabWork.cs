using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class LabWork : IScored
{
    private readonly User _author;
    private readonly IdentifierGenerator _generator;

    private LabWork(
        IdentifierGenerator generator,
        User author,
        string name,
        string description,
        Identifier? parentId,
        Point score,
        string criteria)
    {
        _generator = generator;
        _author = author;
        Name = name;
        Description = description;
        ParentId = parentId;
        Score = score;
        Criteria = criteria;
        Id = _generator.NewId();
    }

    public Identifier Id { get; }

    public string AuthorName => _author.Name;

    public string Name { get; private set; }

    public string Description { get; private set; }

    public Identifier? ParentId { get; }

    public Point Score { get; }

    public string Criteria { get; private set; }

    public bool TryChangeName(string newName, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return false;

        Name = newName;
        return true;
    }

    public bool TryChangeDescription(string newDescription, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return false;

        Description = newDescription;
        return true;
    }

    public bool TryChangeCriteria(string newCriteria, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return false;

        Criteria = newCriteria;
        return true;
    }

    IScored IScored.Clone()
    {
        return Clone();
    }

    public LabWork Clone()
    {
        return new LabWork(_generator, _author, Name, Description, Id, Score, Criteria);
    }

    public class LabWorkFactory : IScoredFactory
    {
        private readonly IdentifierGenerator _generator;
        private readonly User _author;

        public LabWorkFactory(IdentifierGenerator generator, User author)
        {
            _generator = generator;
            _author = author;
        }

        public IScored Create(string name, string description, Point score, string criteria)
        {
            return new LabWork(_generator, _author, name, description, null, score, criteria);
        }
    }
}
