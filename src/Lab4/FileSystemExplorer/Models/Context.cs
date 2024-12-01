using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;

public class Context
{
    public IFileSystem FileSystem { get; set; } = new NoneFileSystem();
}