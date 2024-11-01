using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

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

    public bool TryChangeContent(string newContent, User user)
    {
        if (user.Id.Equals(_author.Id) is false) return false;

        Content = newContent;
        return true;
    }

    INotScored INotScored.Clone()
    {
        return Clone();
    }

    public LectureMaterials Clone()
    {
        return new LectureMaterials(_generator, _author, Name, Description, Id, Content);
    }

    public class LectureMMaterialsFactory : INotScoredFactory
    {
        private readonly IdentifierGenerator _generator;
        private readonly User _author;

        public LectureMMaterialsFactory(IdentifierGenerator generator, User author)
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
