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
        if (!movable.TryApplyForce(_force))
        {
            IErrorWriter writer = new ForceLimitViolatedWriter("Force limit violated: " + _force.ToString() + " is too much");
            return new SimulationResult.SimulationFailure(writer);
        }

        SimulationResult segmentResult = _segment.SimulatePart(movable);

        movable.TryApplyForce(Force.Zero);
        return segmentResult;
    }
}
