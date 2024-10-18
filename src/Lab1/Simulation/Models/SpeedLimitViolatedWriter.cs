namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class SpeedLimitViolatedWriter : IErrorWriter
{
    public string ErrorMessage { get; }

    public SpeedLimitViolatedWriter(string errorMessage)
    {
        ErrorMessage = errorMessage;
    }
}
