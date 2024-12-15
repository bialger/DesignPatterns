using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.FileTreeStructure;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

public class LocalFileSystem : IFileSystem
{
    private string _rootPath;

    public LocalFileSystem(string rootPath)
    {
        _rootPath = rootPath;
    }

    public DirectoryOperationResult GoToDirectory(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return new DirectoryOperationResult.UnknownFailure("Path is empty");
        }

        string? potentialPath = ResolvePath(path);

        if (potentialPath is null)
        {
            return new DirectoryOperationResult.NotExistsFailure();
        }

        var info = new DirectoryInfo(potentialPath);

        if (info.Exists is false)
        {
            return new DirectoryOperationResult.NotExistsFailure();
        }

        if (info.Attributes.HasFlag(FileAttributes.Directory) is false)
        {
            return new DirectoryOperationResult.IsFileFailure();
        }

        try
        {
            IEnumerable<string> accessCheck = Directory.EnumerateFileSystemEntries(potentialPath);

            // Check the ability to access anything in the directory
            foreach (string tmp in accessCheck)
            {
                break;
            }
        }
        catch (UnauthorizedAccessException)
        {
            return new DirectoryOperationResult.AccessDeniedFailure();
        }
        catch (IOException)
        {
            return new DirectoryOperationResult.IsFileFailure();
        }
        catch (Exception e)
        {
            return new DirectoryOperationResult.UnknownFailure(e.Message);
        }

        _rootPath = potentialPath;
        return new DirectoryOperationResult.Success(_rootPath);
    }

    public DirectoryOperationResult CreateDirectoryTree(int depth, OutputFormatter outputFormatter)
    {
        if (string.IsNullOrWhiteSpace(_rootPath))
        {
            return new DirectoryOperationResult.UnknownFailure("Root path is empty");
        }

        if (depth < 0)
        {
            return new DirectoryOperationResult.UnknownFailure("Depth can't be negative");
        }

        if (depth == 0)
        {
            return new DirectoryOperationResult.Success(outputFormatter.FormatDirectory(_rootPath, depth, depth));
        }

        try
        {
            IFileTreeElement root = new LocalFileTreeElementFactory().Create(new PathWithDepth(_rootPath, depth));
            var visitor = new FormattingFileTreeElementVisitor(depth, outputFormatter);
            return new DirectoryOperationResult.Success(root.Accept(visitor));
        }
        catch (UnauthorizedAccessException)
        {
            return new DirectoryOperationResult.AccessDeniedFailure();
        }
        catch (Exception e)
        {
            return new DirectoryOperationResult.UnknownFailure(e.Message);
        }
    }

    public FileOperationResult ReadFile(string path, IWriter writer)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return new FileOperationResult.UnknownFailure("Path is empty");
        }

        string? resolvedPath = ResolvePath(path);

        if (resolvedPath is null)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (File.Exists(resolvedPath) is false)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (new FileInfo(resolvedPath).Attributes.HasFlag(FileAttributes.Directory))
        {
            return new FileOperationResult.IsDirectoryFailure();
        }

        try
        {
            string content = File.ReadAllText(resolvedPath);
            writer.WriteLine(content);
            return new FileOperationResult.Success(resolvedPath);
        }
        catch (UnauthorizedAccessException)
        {
            return new FileOperationResult.AccessDeniedFailure();
        }
        catch (Exception e)
        {
            return new FileOperationResult.UnknownFailure(e.Message);
        }
    }

    public FileOperationResult CopyFile(string sourcePath, string destinationPath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(destinationPath))
        {
            return new FileOperationResult.UnknownFailure("Paths are empty");
        }

        string? resolvedSourcePath = ResolvePath(sourcePath);
        string? resolvedDestinationPath = ResolvePath(destinationPath);

        if (resolvedDestinationPath is null || resolvedSourcePath is null)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (File.Exists(resolvedSourcePath) is false)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (new FileInfo(resolvedSourcePath).Attributes.HasFlag(FileAttributes.Directory) ||
            new FileInfo(resolvedDestinationPath).Attributes.HasFlag(FileAttributes.Directory))
        {
            return new FileOperationResult.IsDirectoryFailure();
        }

        try
        {
            File.Copy(resolvedSourcePath, resolvedDestinationPath, true);
            return new FileOperationResult.Success(resolvedDestinationPath);
        }
        catch (UnauthorizedAccessException)
        {
            return new FileOperationResult.AccessDeniedFailure();
        }
        catch (Exception e)
        {
            return new FileOperationResult.UnknownFailure(e.Message);
        }
    }

    public FileOperationResult DeleteFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return new FileOperationResult.UnknownFailure("Path is empty");
        }

        string? resolvedPath = ResolvePath(path);

        if (resolvedPath is null)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (File.Exists(resolvedPath) is false)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (new FileInfo(resolvedPath).Attributes.HasFlag(FileAttributes.Directory))
        {
            return new FileOperationResult.IsDirectoryFailure();
        }

        try
        {
            File.Delete(resolvedPath);
            return new FileOperationResult.Success(resolvedPath);
        }
        catch (UnauthorizedAccessException)
        {
            return new FileOperationResult.AccessDeniedFailure();
        }
        catch (Exception e)
        {
            return new FileOperationResult.UnknownFailure(e.Message);
        }
    }

    public FileOperationResult RenameFile(string oldPath, string newFilename)
    {
        if (string.IsNullOrWhiteSpace(oldPath) || string.IsNullOrWhiteSpace(newFilename))
        {
            return new FileOperationResult.UnknownFailure("Paths are empty");
        }

        string? resolvedOldPath = ResolvePath(oldPath);

        if (resolvedOldPath is null)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (new FileInfo(resolvedOldPath).Attributes.HasFlag(FileAttributes.Directory))
        {
            return new FileOperationResult.IsDirectoryFailure();
        }

        string? resolvedNewPath = ResolvePath(Path.Combine(Path.GetDirectoryName(resolvedOldPath) ?? string.Empty, newFilename));

        if (resolvedNewPath is null)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (File.Exists(resolvedOldPath) is false)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (new FileInfo(resolvedNewPath).Attributes.HasFlag(FileAttributes.Directory))
        {
            return new FileOperationResult.IsDirectoryFailure();
        }

        try
        {
            File.Move(resolvedOldPath, resolvedNewPath);
            return new FileOperationResult.Success(resolvedNewPath);
        }
        catch (UnauthorizedAccessException)
        {
            return new FileOperationResult.AccessDeniedFailure();
        }
        catch (Exception e)
        {
            return new FileOperationResult.UnknownFailure(e.Message);
        }
    }

    public FileOperationResult MoveFile(string sourcePath, string destinationPath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(destinationPath))
        {
            return new FileOperationResult.UnknownFailure("Paths are empty");
        }

        string? resolvedSourcePath = ResolvePath(sourcePath);
        string? resolvedDestinationPath = ResolvePath(destinationPath);

        if (resolvedDestinationPath is null || resolvedSourcePath is null)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (File.Exists(resolvedSourcePath) is false)
        {
            return new FileOperationResult.NotExistsFailure();
        }

        if (new FileInfo(resolvedSourcePath).Attributes.HasFlag(FileAttributes.Directory) ||
            new FileInfo(resolvedDestinationPath).Attributes.HasFlag(FileAttributes.Directory))
        {
            return new FileOperationResult.IsDirectoryFailure();
        }

        try
        {
            File.Move(resolvedSourcePath, resolvedDestinationPath);
            return new FileOperationResult.Success(resolvedDestinationPath);
        }
        catch (UnauthorizedAccessException)
        {
            return new FileOperationResult.AccessDeniedFailure();
        }
        catch (Exception e)
        {
            return new FileOperationResult.UnknownFailure(e.Message);
        }
    }

    private string? ResolvePath(string inputPath)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            return null;
        }

        if (Path.IsPathRooted(inputPath))
        {
            return Path.GetFullPath(inputPath);
        }

        if (string.IsNullOrWhiteSpace(_rootPath))
        {
            return null;
        }

        try
        {
            string combinedPath = Path.Combine(_rootPath, inputPath);
            return Path.GetFullPath(combinedPath);
        }
        catch
        {
            return null;
        }
    }

    public class Factory : IFileSystemFactory
    {
        public ConnectionResult Create(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return new ConnectionResult.UnknownFailure("Path is empty");
            }

            if (Directory.Exists(path) is false)
            {
                return new ConnectionResult.NotExistsFailure();
            }

            try
            {
                IEnumerable<string> accessCheck = Directory.EnumerateFileSystemEntries(path);

                // Check the ability to access anything in the directory
                foreach (string tmp in accessCheck)
                {
                    break;
                }
            }
            catch (UnauthorizedAccessException)
            {
                return new ConnectionResult.AccessDeniedFailure();
            }
            catch (IOException)
            {
                return new ConnectionResult.IsFileFailure();
            }
            catch (Exception e)
            {
                return new ConnectionResult.UnknownFailure(e.Message);
            }

            return new ConnectionResult.Success(new LocalFileSystem(path));
        }
    }
}
