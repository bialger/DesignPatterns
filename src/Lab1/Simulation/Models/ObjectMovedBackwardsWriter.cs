namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class ObjectMovedBackwardsWriter : IErrorWriter
{
    public string ErrorMessage { get; }

    public ObjectMovedBackwardsWriter(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }
}
