namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class IncorrectOutputModeWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "Incorrect output mode.";
}
