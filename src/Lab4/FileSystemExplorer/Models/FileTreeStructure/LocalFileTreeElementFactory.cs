namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.FileTreeStructure;

public class LocalFileTreeElementFactory
{
    public IFileTreeElement Create(PathWithDepth path)
    {
        if (Directory.Exists(path.Path))
        {
            string name = Path.GetFileName(path.Path);

            if (path.Depth == 0)
            {
                return new LocalDirectoryElement(name, []);
            }

            IEnumerable<string> names = Directory
                .EnumerateFileSystemEntries(path.Path)
                .Select(Path.GetFileName)
                .Where(x => x is not null)
                .Cast<string>();

            IFileTreeElement[] components = names
                .Select(entry => new PathWithDepth(Path.Combine(path.Path, entry), path.Depth - 1))
                .Select(Create)
                .ToArray();

            return new LocalDirectoryElement(name, components);
        }

        if (File.Exists(path.Path))
        {
            string name = Path.GetFileName(path.Path);
            return new LocalFileElement(name);
        }

        throw new InvalidOperationException($"File system component at {path} is not found");
    }
}