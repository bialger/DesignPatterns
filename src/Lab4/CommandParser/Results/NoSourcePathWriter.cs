namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class NoSourcePathWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "No source path provided";
}
