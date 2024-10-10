using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public interface IRoutePart
{
    SimulationResult SimulatePart(IMovable movable);
}
