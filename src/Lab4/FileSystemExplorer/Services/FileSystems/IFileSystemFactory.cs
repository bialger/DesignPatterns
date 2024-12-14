using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

public interface IFileSystemFactory
{
    ConnectionResult Create(string path);
}