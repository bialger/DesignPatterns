using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public interface ICommandBuilder
{
    ICommandBuilder SetFileSystem(IFileSystem fileSystem);

    ICommand Build();
}
