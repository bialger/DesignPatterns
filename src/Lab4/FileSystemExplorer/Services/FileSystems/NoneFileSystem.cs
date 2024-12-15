using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

public class NoneFileSystem : IFileSystem
{
    public DirectoryOperationResult GoToDirectory(string path)
    {
        return new DirectoryOperationResult.UnknownFailure("File system is not available.");
    }

    public DirectoryOperationResult CreateDirectoryTree(int depth, OutputFormatter outputFormatter)
    {
        return new DirectoryOperationResult.UnknownFailure("File system is not available.");
    }

    public FileOperationResult ReadFile(string path, IWriter writer)
    {
        return new FileOperationResult.UnknownFailure("File system is not available.");
    }

    public FileOperationResult CopyFile(string sourcePath, string destinationPath)
    {
        return new FileOperationResult.UnknownFailure("File system is not available.");
    }

    public FileOperationResult DeleteFile(string path)
    {
        return new FileOperationResult.UnknownFailure("File system is not available.");
    }

    public FileOperationResult RenameFile(string oldPath, string newFilename)
    {
        return new FileOperationResult.UnknownFailure("File system is not available.");
    }

    public FileOperationResult MoveFile(string sourcePath, string destinationPath)
    {
        return new FileOperationResult.UnknownFailure("File system is not available.");
    }

    public class Factory : IFileSystemFactory
    {
        public ConnectionResult Create(string path)
        {
            return new ConnectionResult.Success(new NoneFileSystem());
        }
    }
}
