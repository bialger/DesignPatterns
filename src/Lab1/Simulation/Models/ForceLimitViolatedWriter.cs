using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class ForceLimitViolatedWriter : IErrorWriter
{
    public string ErrorMessage { get; }

    public ForceLimitViolatedWriter(Force force, Force? forceLimit)
    {
        var messageBuilder = new StringBuilder();
        messageBuilder.Append("Speed limit violated: ");
        messageBuilder.Append(force);

        if (forceLimit is null)
        {
            messageBuilder.Append(" is too much");
        }
        else
        {
            messageBuilder.Append(" exceeds speed limit of ");
            messageBuilder.Append(forceLimit);
        }

        ErrorMessage = messageBuilder.ToString();
    }
}
