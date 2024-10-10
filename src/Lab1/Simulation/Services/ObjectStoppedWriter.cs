namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

public class ObjectStoppedWriter : IErrorWriter
{
    private string ErrorMessage { get; }

    public ObjectStoppedWriter(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }

    public string GetErrorMessage()
    {
        return ErrorMessage;
    }
}
