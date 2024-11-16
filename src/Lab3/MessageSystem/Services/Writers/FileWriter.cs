namespace Itmo.ObjectOrientedProgramming.Lab3.MessageSystem.Services.Writers;

public class FileWriter : IWriter
{
    private readonly string _path;

    public FileWriter(string path)
    {
        _path = path;
    }

    public void WriteLine(string line)
    {
        string correctNewLine = line.Replace("\n", Environment.NewLine, StringComparison.Ordinal);
        File.AppendAllText(_path, $"{correctNewLine}{Environment.NewLine}");
    }

    public void Clean()
    {
        File.Create(_path).Close();
    }
}