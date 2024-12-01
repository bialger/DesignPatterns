using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

[GenerateBuilder]
public partial record MoveFileCommandParameters(
    [RequiredValue] string SourcePath,
    [RequiredValue] string DestinationPath);
