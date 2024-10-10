namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

public class SpeedLimitViolatedWriter : IErrorWriter
{
    private string ErrorMessage { get; }

    public SpeedLimitViolatedWriter(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }

    public string GetErrorMessage()
    {
        return ErrorMessage;
    }
}
