namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class ForceLimitViolatedWriter : IErrorWriter
{
    public string ErrorMessage { get; }

    public ForceLimitViolatedWriter(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }
}
