using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

public interface IRoutePart
{
    public SimulationResult SimulatePart(IMovable movable);
}
