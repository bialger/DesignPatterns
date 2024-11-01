namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class LectureMaterials : INotScored
{
    private readonly User _author;

    public LectureMaterials(User author, string name, string description, Guid? parentId, string content)
    {
        _author = author;
        Name = name;
        Description = description;
        ParentId = parentId;
        Content = content;
        Id = Guid.NewGuid();
    }

    public Guid Id { get; }

    public string AuthorName => _author.Name;

    public string Name { get; private set; }

    public string Description { get; private set; }

    public Guid? ParentId { get; }

    public string Content { get; private set; }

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

    public bool TryChangeContent(string newContent, User user)
    {
        if (user.Id != _author.Id) return false;

        Content = newContent;
        return true;
    }

    INotScored INotScored.Clone()
    {
        return Clone();
    }

    public LectureMaterials Clone()
    {
        return new LectureMaterials(_author, Name, Description, Id, Content);
    }
}
