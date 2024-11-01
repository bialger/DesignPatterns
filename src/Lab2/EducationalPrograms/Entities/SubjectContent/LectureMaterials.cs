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
}
