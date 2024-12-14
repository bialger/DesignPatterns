namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.FileTreeStructure;

public interface IFileTreeElementVisitor
{
    string Visit(LocalFileElement localFile);

    string Visit(LocalDirectoryElement directory);
}
