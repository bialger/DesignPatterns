namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class IncorrectConnectionModeWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "Incorrect connection mode.";
}
