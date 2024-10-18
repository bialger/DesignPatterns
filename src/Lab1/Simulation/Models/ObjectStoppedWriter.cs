namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class ObjectStoppedWriter : IErrorWriter
{
    public string ErrorMessage { get; }

    public ObjectStoppedWriter(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }
}
