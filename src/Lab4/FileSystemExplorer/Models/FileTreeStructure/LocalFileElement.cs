namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.FileTreeStructure;

public class LocalFileElement : IFileTreeElement
{
    public LocalFileElement(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public string Accept(IFileTreeElementVisitor visitor)
    {
        return visitor.Visit(this);
    }
}
