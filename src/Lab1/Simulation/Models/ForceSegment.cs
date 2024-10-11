using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class ForceSegment : IRoutePart
{
    private readonly Coordinate _length;
    private readonly Force _force;

    public ForceSegment(Coordinate length, Force force)
    {
        _length = length;
        _force = force;
    }

    public SimulationResult SimulatePart(IMovable movable)
    {
        if (!movable.TryApplyForce(_force))
        {
            IErrorWriter writer = new ForceLimitViolatedWriter("Force limit violated: " + _force.ToString() + " is too much");
            return new SimulationResult.SimulationFailure(writer);
        }

        Coordinate currentPosition = Coordinate.Zero;
        Time currentTime = Time.Zero;

        while (currentPosition < _length)
        {
            Coordinate deltaPosition = movable.DoElementaryMovement();

            if (deltaPosition == Coordinate.Zero)
            {
                IErrorWriter writer = new ObjectStoppedWriter("Object stopped on force segment");
                return new SimulationResult.SimulationFailure(writer);
            }

            if (deltaPosition < Coordinate.Zero)
            {
                IErrorWriter writer = new ObjectMovedBackwardsWriter("Object moved backwards on force segment");
                return new SimulationResult.SimulationFailure(writer);
            }

            currentPosition += deltaPosition;
            currentTime += movable.GetElementaryTime();
        }

        movable.TryApplyForce(Force.Zero);
        return new SimulationResult.SimulationSuccess(currentTime);
    }
}
