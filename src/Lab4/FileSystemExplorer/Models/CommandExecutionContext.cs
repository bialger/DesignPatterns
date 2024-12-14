using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;

public class CommandExecutionContext
{
    public IFileSystem FileSystem { get; set; } = new NoneFileSystem();

    public OutputFormatter OutputFormat { get; set; } = new OutputFormatter.OutputFormatterBuilder().Build();
}