using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

[GenerateBuilder]
public partial record RenameFileCommandParameters([RequiredValue] string OldPath, [RequiredValue] string NewName);
