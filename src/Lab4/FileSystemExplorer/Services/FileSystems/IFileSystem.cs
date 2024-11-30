using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

public interface IFileSystem
{
    string CurrentRoot { get; }

    DirectoryOperationResult Connect(string path);

    void Disconnect();

    DirectoryOperationResult GoToDirectory(string path);

    DirectoryOperationResult CreateDirectoryTree(int depth, OutputFormatter outputFormatter);

    FileOperationResult ReadFile(string path, IWriter writer);

    FileOperationResult CopyFile(string sourcePath, string destinationPath);

    FileOperationResult DeleteFile(string path);

    FileOperationResult RenameFile(string oldPath, string newFilename);

    FileOperationResult MoveFile(string sourcePath, string destinationPath);
}
