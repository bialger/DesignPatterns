namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class NoDestinationPathWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "Destination path is not specified.";
}
