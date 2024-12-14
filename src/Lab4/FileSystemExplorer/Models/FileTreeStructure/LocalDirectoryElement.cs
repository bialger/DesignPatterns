namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.FileTreeStructure;

public class LocalDirectoryElement : IFileTreeElement
{
    public LocalDirectoryElement(string name, IEnumerable<IFileTreeElement> elements)
    {
        Name = name;
        Elements = elements;
    }

    public string Name { get; }

    public IEnumerable<IFileTreeElement> Elements { get; }

    public string Accept(IFileTreeElementVisitor visitor)
    {
        return visitor.Visit(this);
    }
}