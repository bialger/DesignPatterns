using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class SpeedLimitViolatedWriter : IErrorWriter
{
    public string ErrorMessage { get; }

    public SpeedLimitViolatedWriter(Velocity velocity, Velocity? speedLimit)
    {
        var messageBuilder = new StringBuilder();
        messageBuilder.Append("Speed limit violated: ");
        messageBuilder.Append(velocity);

        if (speedLimit is null)
        {
            messageBuilder.Append(" is too much");
        }
        else
        {
            messageBuilder.Append(" exceeds speed limit of ");
            messageBuilder.Append(speedLimit);
        }

        ErrorMessage = messageBuilder.ToString();
    }
}
