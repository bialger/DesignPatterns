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

    public class LabWorkBuilder : IScoredBuilder
    {
        private readonly IdentifierGenerator _generator;
        private readonly Identifier? _parentId;
        private User? _author;
        private string? _name;
        private string? _description;
        private Score? _score;
        private string? _criteria;

        public LabWorkBuilder(IdentifierGenerator generator, Identifier? parentId)
        {
            _generator = generator;
            _parentId = parentId;
            _author = null;
            _name = null;
            _description = null;
            _score = null;
            _criteria = null;
        }

        public IScoredBuilder SetAuthor(User author)
        {
            _author = author;
            return this;
        }

        public IScoredBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public IScoredBuilder SetDescription(string description)
        {
            _description = description;
            return this;
        }

        public IScoredBuilder SetScore(Score score)
        {
            _score = score;
            return this;
        }

        public IScoredBuilder SetCriteria(string criteria)
        {
            _criteria = criteria;
            return this;
        }

        public IScored Build()
        {
            if (_author is null)
            {
                throw new ArgumentNullException($"Author is not set");
            }

            if (_name is null)
            {
                throw new ArgumentNullException($"Name is not set");
            }

            if (_description is null)
            {
                throw new ArgumentNullException($"Description is not set");
            }

            if (_score is null)
            {
                throw new ArgumentNullException($"Score is not set");
            }

            if (_criteria is null)
            {
                throw new ArgumentNullException($"Criteria is not set");
            }

            return new LabWork(_generator, _author, _name, _description, _parentId, _score, _criteria);
        }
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

    public class LabWorkCreatingDirector
    {
        private readonly IdentifierGenerator _generator;
        private readonly User _author;

        public LabWorkCreatingDirector(IdentifierGenerator generator, User author)
        {
            _generator = generator;
            _author = author;
        }

        public IScoredBuilder CreateFromOther(LabWork other)
        {
            return new LabWorkBuilder(_generator, other.ParentId)
                .SetAuthor(_author)
                .SetName(other.Name)
                .SetDescription(other.Description)
                .SetScore(other.Score)
                .SetCriteria(other.Criteria);
        }
    }
}
