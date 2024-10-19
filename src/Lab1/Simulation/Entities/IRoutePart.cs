using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public interface IRoutePart
{
    SimulationResult SimulatePart(IMovable movable);
}
