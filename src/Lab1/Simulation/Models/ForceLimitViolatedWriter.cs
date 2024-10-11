namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class ForceLimitViolatedWriter : IErrorWriter
{
    private string ErrorMessage { get; }

    public ForceLimitViolatedWriter(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }

    public string GetErrorMessage()
    {
        return ErrorMessage;
    }
}
