using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public class BasicSegment : IRoutePart
{
    private readonly Coordinate _length;

    public BasicSegment(Coordinate length)
    {
        _length = length;
    }

    public SimulationResult SimulatePart(IMovable movable)
    {
        return movable.SimulateDistance(_length);
    }
}
