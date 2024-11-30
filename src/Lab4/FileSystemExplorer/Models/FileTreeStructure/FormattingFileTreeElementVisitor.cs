using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.FileTreeStructure;

public class FormattingFileTreeElementVisitor : IFileTreeElementVisitor
{
    private readonly int _maxDepth;
    private readonly OutputFormatter _formatter;
    private int _depth;

    public FormattingFileTreeElementVisitor(int maxDepth, OutputFormatter formatter)
    {
        _maxDepth = maxDepth;
        _formatter = formatter;
        _depth = 0;
    }

    public string Visit(LocalFileElement localFile)
    {
        return _formatter.FormatFile(localFile.Name, _depth, _maxDepth);
    }

    public string Visit(LocalDirectoryElement directory)
    {
        StringBuilder result = new();
        result.Append(_formatter.FormatDirectory(directory.Name, _depth, _maxDepth));

        if (_depth >= _maxDepth) return result.ToString();

        _depth += 1;

        foreach (IFileTreeElement element in directory.Elements)
        {
            result.Append(element.Accept(this));
        }

        _depth -= 1;

        return result.ToString();
    }
}
