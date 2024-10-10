using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public class BasicSegment : IRoutePart
{
    private readonly Coordinate _length;

    public BasicSegment(Coordinate length)
    {
        _length = length;
    }

    public SimulationResult SimulatePart(IMovable movable)
    {
        var currentPosition = Coordinate.FromSgsUnit(0);
        var currentTime = Time.FromSgsUnit(0);

        while (currentPosition < _length)
        {
            Coordinate deltaPosition = movable.DoElementaryMovement();

            if (deltaPosition == Coordinate.FromSgsUnit(0))
            {
                IErrorWriter writer = new ObjectStoppedWriter("Object stopped on basic segment");
                return new SimulationResult.SimulationFailure(writer);
            }

            if (deltaPosition < Coordinate.FromSgsUnit(0))
            {
                IErrorWriter writer = new ObjectMovedBackwardsWriter("Object moved backwards on basic segment");
                return new SimulationResult.SimulationFailure(writer);
            }

            currentPosition += deltaPosition;
            currentTime += movable.GetElementaryTime();
        }

        return new SimulationResult.SimulationSuccess(currentTime);
    }
}
