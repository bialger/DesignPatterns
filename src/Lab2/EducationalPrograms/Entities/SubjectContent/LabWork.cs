using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;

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
        Score score,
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

    public Score Score { get; }

    public string Criteria { get; private set; }

    public ChangeResult TryChangeName(string newName, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return new ChangeResult.NotAuthorFailure();

        Name = newName;
        return new ChangeResult.Success();
    }

    public ChangeResult TryChangeDescription(string newDescription, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return new ChangeResult.NotAuthorFailure();

        Description = newDescription;
        return new ChangeResult.Success();
    }

    public ChangeResult TryChangeCriteria(string newCriteria, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return new ChangeResult.NotAuthorFailure();

        Criteria = newCriteria;
        return new ChangeResult.Success();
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

        public IScored Create(string name, string description, Score score, string criteria)
        {
            return new LabWork(_generator, _author, name, description, null, score, criteria);
        }
    }
}
