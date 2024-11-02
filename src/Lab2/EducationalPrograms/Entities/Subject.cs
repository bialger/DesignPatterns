using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class Subject : IUnique
{
    private readonly User _author;

    private Subject(
        Identifier id,
        User author,
        Identifier? parentId,
        string name,
        ISubjectTest endTest,
        IEnumerable<IScored> scoredWorks,
        IEnumerable<INotScored> materials)
    {
        _author = author;
        Id = id;
        ParentId = parentId;
        Name = name;
        EndTest = endTest;
        ScoredWorks = scoredWorks;
        Materials = materials;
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

    public class SubjectBuilder
    {
        private readonly List<IScored> _scoredWorks;
        private readonly List<INotScored> _materials;
        private readonly IdentifierGenerator _generator;
        private Identifier? _parentId;
        private User? _author;
        private string? _name;
        private ISubjectTest? _endTest;

        public SubjectBuilder(IdentifierGenerator generator)
        {
            _scoredWorks = new List<IScored>();
            _materials = new List<INotScored>();
            _generator = generator;
            _parentId = null;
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

        public SubjectBuilder AddParentId(Identifier parentId)
        {
            _parentId = parentId;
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

            if (_endTest.CanBePassed(new Score(_scoredWorks.Sum(work => work.Score.Value))) is false)
                return new SubjectBuildResult.NotMaxScoreFailure();

            return new SubjectBuildResult.Success(new Subject(
                _generator.NewId(),
                _author,
                _parentId,
                _name,
                _endTest,
                _scoredWorks,
                _materials));
        }
    }

    public class SubjectCreatingDirector
    {
        private readonly IdentifierGenerator _generator;
        private readonly User _author;

        public SubjectCreatingDirector(IdentifierGenerator generator, User author)
        {
            _generator = generator;
            _author = author;
        }

        public SubjectBuilder CreateFromOther(Subject other)
        {
            var builder = new SubjectBuilder(_generator);
            builder.SetAuthor(_author)
                .SetName(other.Name)
                .SetEndTest(other.EndTest)
                .AddParentId(other.Id);

            foreach (IScored scoredWork in other.ScoredWorks)
            {
                builder.AddScoredWork(scoredWork.Clone());
            }

            foreach (INotScored material in other.Materials)
            {
                builder.AddMaterial(material.Clone());
            }

            return builder;
        }
    }
}