namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class NoOldPathWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "Old path is not specified";
}
