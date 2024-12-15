namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class NoPathWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "No path provided";
}
