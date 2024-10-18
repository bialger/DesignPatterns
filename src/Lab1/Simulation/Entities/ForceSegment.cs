using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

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
        if (movable.TryApplyForce(_force) is false)
        {
            IErrorWriter writer = new ForceLimitViolatedWriter(_force, null);
            return new SimulationResult.SimulationFailure(writer);
        }

        SimulationResult segmentResult = movable.SimulateDistance(_length);

        movable.TryApplyForce(Force.Zero);
        return segmentResult;
    }
}
