namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.FileTreeStructure;

public interface IFileTreeElement
{
    string Name { get; }

    string Accept(IFileTreeElementVisitor visitor);
}
