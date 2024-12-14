using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.Writers;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class ReadFileCommand : ICommand, IEquatable<ReadFileCommand>
{
    private readonly string _path;
    private readonly IWriter _writer;

    public ReadFileCommand(ReadFileCommandParameters parameters)
    {
        _path = parameters.Path;
        _writer = parameters.Writer ?? new ConsoleWriter();
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        FileOperationResult result = context.FileSystem.ReadFile(_path, _writer);

        if (result is FileOperationResult.Success success)
        {
            return new CommandExecutionResult.Success($"File {success.Result} read successfully.");
        }

        IErrorWriter errorWriter = result switch
        {
            FileOperationResult.NotExistsFailure => new NotExistsWriter(_path),
            FileOperationResult.AccessDeniedFailure => new AccessDeniedWriter(_path),
            FileOperationResult.IsDirectoryFailure => new IsFileWriter(_path),
            FileOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new OperationCanceledException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(ReadFileCommand? other)
    {
        return other is not null && _path == other._path;
    }

    public bool Equals(ICommand? other)
    {
        return other is ReadFileCommand readFileCommand && Equals(readFileCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is ReadFileCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _path.GetHashCode(StringComparison.InvariantCulture);
    }
}
