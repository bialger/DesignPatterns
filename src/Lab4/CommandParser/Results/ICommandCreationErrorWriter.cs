namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public interface ICommandCreationErrorWriter
{
    string ErrorMessage { get; }
}