namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class NoNewNameWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "No new name provided.";
}
