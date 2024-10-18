using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public class ForceSegment : IRoutePart
{
    private readonly Force _force;
    private readonly BasicSegment _segment;

    public ForceSegment(Coordinate length, Force force)
    {
        _force = force;
        _segment = new BasicSegment(length);
    }

    public SimulationResult SimulatePart(IMovable movable)
    {
        if (movable.TryApplyForce(_force) is false)
        {
            IErrorWriter writer = new ForceLimitViolatedWriter(_force, null);
            return new SimulationResult.SimulationFailure(writer);
        }

        SimulationResult segmentResult = _segment.SimulatePart(movable);

        movable.TryApplyForce(Force.Zero);
        return segmentResult;
    }
}
