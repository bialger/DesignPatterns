namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

public class ObjectMovedBackwardsWriter : IErrorWriter
{
    private string ErrorMessage { get; }

    public ObjectMovedBackwardsWriter(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }

    public string GetErrorMessage()
    {
        return ErrorMessage;
    }
}
