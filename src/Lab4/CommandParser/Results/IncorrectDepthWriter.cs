namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;

public class IncorrectDepthWriter : ICommandCreationErrorWriter
{
    public IncorrectDepthWriter(int depth)
    {
        ErrorMessage = $"Incorrect depth value: {depth}.";
    }

    public string ErrorMessage { get; }
}
