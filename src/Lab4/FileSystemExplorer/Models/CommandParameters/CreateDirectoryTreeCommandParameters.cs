using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services;
using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;

[GenerateBuilder]
public partial record CreateDirectoryTreeCommandParameters(int Depth = 1, OutputFormatter? Formatter = null);
