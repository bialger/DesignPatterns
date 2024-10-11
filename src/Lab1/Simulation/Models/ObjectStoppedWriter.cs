namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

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
