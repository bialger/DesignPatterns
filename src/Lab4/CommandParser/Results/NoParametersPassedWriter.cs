namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class NoParametersPassedWriter : ICommandCreationErrorWriter
{
    public string ErrorMessage { get; } = "No parameters passed";
}
