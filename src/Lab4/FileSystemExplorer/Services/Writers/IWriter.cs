namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

public interface IWriter
{
    void WriteLine(string line);

    void Clean();
}
