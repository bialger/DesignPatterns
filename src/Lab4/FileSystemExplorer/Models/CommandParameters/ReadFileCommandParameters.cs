using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;
using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

[GenerateBuilder]
public partial record ReadFileCommandParameters([RequiredValue] string Path, [RequiredValue] IWriter Writer);
