namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.FileTreeStructure;

public class LocalFileTreeElementFactory
{
    public IFileTreeElement Create(string path)
    {
        if (Directory.Exists(path))
        {
            string? name = Path.GetFileName(path);

            IEnumerable<string> names = Directory
                .EnumerateFileSystemEntries(path)
                .Select(Path.GetFileName)
                .Where(x => x is not null)
                .Cast<string>();

            IFileTreeElement[] components = names
                .Select(entry => Path.Combine(path, entry))
                .Select(Create)
                .ToArray();

            return new LocalDirectoryElement(name ?? string.Empty, components);
        }

        if (File.Exists(path))
        {
            string name = Path.GetFileName(path);
            return new LocalFileElement(name);
        }

        throw new InvalidOperationException($"File system component at {path} is not found");
    }
}