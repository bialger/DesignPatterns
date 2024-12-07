using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;
using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

[GenerateBuilder]
public partial record ConnectCommandParameters(
    [RequiredValue] string Path,
    IFileSystemFactory? FileSystemFactory = null);
