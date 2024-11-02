using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;

public class LectureMaterials : INotScored
{
    private readonly User _author;
    private readonly IdentifierGenerator _generator;

    private LectureMaterials(
        IdentifierGenerator generator,
        User author,
        string name,
        string description,
        Identifier? parentId,
        string content)
    {
        _generator = generator;
        _author = author;
        Name = name;
        Description = description;
        ParentId = parentId;
        Content = content;
        Id = _generator.NewId();
    }

    public Identifier Id { get; }

    public string AuthorName => _author.Name;

    public string Name { get; private set; }

    public string Description { get; private set; }

    public Identifier? ParentId { get; }

    public string Content { get; private set; }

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

    public ChangeResult TryChangeContent(string newContent, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return new ChangeResult.NotAuthorFailure();

        Content = newContent;
        return new ChangeResult.Success();
    }

    INotScored INotScored.Clone()
    {
        return Clone();
    }

    public LectureMaterials Clone()
    {
        return new LectureMaterials(_generator, _author, Name, Description, Id, Content);
    }

    public class LectureMaterialsBuilder : INotScoredBuilder
    {
        private readonly IdentifierGenerator _generator;
        private readonly Identifier? _parentId;
        private User? _author;
        private string? _name;
        private string? _description;
        private string? _content;

        public LectureMaterialsBuilder(IdentifierGenerator generator, Identifier? parentId)
        {
            _generator = generator;
            _parentId = parentId;
            _author = null;
            _name = null;
            _description = null;
            _content = null;
            _parentId = parentId;
        }

        public INotScoredBuilder SetAuthor(User author)
        {
            _author = author;
            return this;
        }

        public INotScoredBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public INotScoredBuilder SetDescription(string description)
        {
            _description = description;
            return this;
        }

        public INotScoredBuilder SetContent(string content)
        {
            _content = content;
            return this;
        }

        public INotScored Build()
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

            if (_content is null)
            {
                throw new ArgumentNullException($"Content is not set");
            }

            return new LectureMaterials(_generator, _author, _name, _description, _parentId, _content);
        }
    }

    public class LectureMaterialsFactory : INotScoredFactory
    {
        private readonly IdentifierGenerator _generator;
        private readonly User _author;

        public LectureMaterialsFactory(IdentifierGenerator generator, User author)
        {
            _generator = generator;
            _author = author;
        }

        public INotScored Create(string name, string description, string content)
        {
            return new LectureMaterials(_generator, _author, name, description, null, content);
        }
    }

    public class LectureMaterialsCreatingDirector
    {
        private readonly IdentifierGenerator _generator;
        private readonly User _author;

        public LectureMaterialsCreatingDirector(IdentifierGenerator generator, User author)
        {
            _generator = generator;
            _author = author;
        }

        public INotScoredBuilder CreateFromOther(LectureMaterials other)
        {
            return new LectureMaterialsBuilder(_generator, other.ParentId)
                .SetAuthor(_author)
                .SetName(other.Name)
                .SetDescription(other.Description)
                .SetContent(other.Content);
        }
    }
}
