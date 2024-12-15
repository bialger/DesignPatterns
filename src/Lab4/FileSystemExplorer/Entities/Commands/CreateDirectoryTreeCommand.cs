using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

public class CreateDirectoryTreeCommand : ICommand, IEquatable<CreateDirectoryTreeCommand>
{
    private readonly int _depth;

    public CreateDirectoryTreeCommand(CreateDirectoryTreeCommandParameters parameters)
    {
        _depth = parameters.Depth;
    }

    public CommandExecutionResult Execute(CommandExecutionContext context)
    {
        DirectoryOperationResult directoryResult = context.FileSystem.CreateDirectoryTree(_depth, context.OutputFormat);

        if (directoryResult is DirectoryOperationResult.Success success)
            return new CommandExecutionResult.Success(success.Result);

        IErrorWriter errorWriter = directoryResult switch
        {
            DirectoryOperationResult.NotExistsFailure => new NotExistsWriter("root"),
            DirectoryOperationResult.AccessDeniedFailure => new AccessDeniedWriter(
                $"somewhere in root with depth {_depth}"),
            DirectoryOperationResult.IsFileFailure => new IsFileWriter("root"),
            DirectoryOperationResult.UnknownFailure unknownFailure => new UnknownErrorWriter(unknownFailure.Message),
            _ => throw new OperationCanceledException(),
        };

        return new CommandExecutionResult.Failure(errorWriter);
    }

    public bool Equals(CreateDirectoryTreeCommand? other)
    {
        return other is not null && _depth == other._depth;
    }

    public bool Equals(ICommand? other)
    {
        return other is CreateDirectoryTreeCommand createDirectoryTreeCommand && Equals(createDirectoryTreeCommand);
    }

    public override bool Equals(object? obj)
    {
        return obj is CreateDirectoryTreeCommand other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _depth.GetHashCode();
    }
}
