using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

[GenerateBuilder]
public partial record BinaryCommandParameters([RequiredValue] string FirstPath, [RequiredValue] string SecondPath);
