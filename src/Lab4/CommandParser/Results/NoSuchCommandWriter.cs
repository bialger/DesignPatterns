namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class NoSuchCommandWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "No known command found in query.";
}