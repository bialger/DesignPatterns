using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class Subject : IUnique, IEquatable<Subject>
{
    private readonly User _author;
    private readonly IdentifierGenerator _generator;

    private Subject(
        IdentifierGenerator generator,
        User author,
        Identifier? parentId,
        string name,
        ISubjectTest endTest,
        IEnumerable<IScored> scoredWorks,
        IEnumerable<INotScored> materials)
    {
        _generator = generator;
        _author = author;
        ParentId = parentId;
        Name = name;
        EndTest = endTest;
        ScoredWorks = scoredWorks;
        Materials = materials;
        Id = _generator.NewId();
    }

    public Identifier Id { get; }

    public Identifier? ParentId { get; }

    public string Name { get; private set; }

    public string AuthorName => _author.Name;

    public ISubjectTest EndTest { get; }

    public IEnumerable<IScored> ScoredWorks { get; }

    public IEnumerable<INotScored> Materials { get; }

    public ChangeResult TryChangeName(string newName, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return new ChangeResult.NotAuthorFailure();

        Name = newName;
        return new ChangeResult.Success();
    }

    public Subject Clone()
    {
        IEnumerable<IScored> newScoredWorks = ScoredWorks.Select(work => work.Clone());
        IEnumerable<INotScored> newMaterials = Materials.Select(material => material.Clone());
        return new Subject(_generator, _author, Id, Name, EndTest, newScoredWorks, newMaterials);
    }

    public bool Equals(Subject? other)
    {
        return other is not null && Id.Equals(other.Id);
    }

    public override bool Equals(object? obj)
    {
        return obj is Subject other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public class SubjectBuilder
    {
        private readonly List<IScored> _scoredWorks;
        private readonly List<INotScored> _materials;
        private readonly IdentifierGenerator _generator;
        private User? _author;
        private string? _name;
        private ISubjectTest? _endTest;

        public SubjectBuilder(IdentifierGenerator generator)
        {
            _scoredWorks = new List<IScored>();
            _materials = new List<INotScored>();
            _generator = generator;
            _author = null;
            _name = null;
            _endTest = null;
        }

        public SubjectBuilder SetAuthor(User author)
        {
            _author = author;
            return this;
        }

        public SubjectBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public SubjectBuilder SetEndTest(ISubjectTest endTest)
        {
            _endTest = endTest;
            return this;
        }

        public SubjectBuilder AddScoredWork(IScored scoredWork)
        {
            _scoredWorks.Add(scoredWork);
            return this;
        }

        public SubjectBuilder AddMaterial(INotScored material)
        {
            _materials.Add(material);
            return this;
        }

        public SubjectBuildResult Build()
        {
            if (_author is null)
            {
                throw new ArgumentNullException($"No author specified");
            }

            if (_name is null)
            {
                throw new ArgumentNullException($"No name specified");
            }

            if (_endTest is null)
            {
                throw new ArgumentNullException($"No end test specified");
            }

            if (_scoredWorks.Sum(work => work.Score.Value) + _endTest.Scores.Value != Score.MaxValue)
                return new SubjectBuildResult.NotMaxScoreFailure();

            return new SubjectBuildResult.Success(new Subject(
                _generator,
                _author,
                null,
                _name,
                _endTest,
                _scoredWorks,
                _materials));
        }
    }
}