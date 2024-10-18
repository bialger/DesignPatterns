using Itmo.ObjectOrientedProgramming.Lab1.Physics.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;

public class Train : IMovable
{
    private readonly Force _forceLimit;
    private readonly MaterialPointSimulator _point;

    public Train(Mass mass, Force forceLimit, Time simulationPrecision)
    {
        _point = new MaterialPointSimulator(mass, simulationPrecision);
        _forceLimit = forceLimit;
    }

    public Velocity ObjectVelocity => _point.PointVelocity;

    public bool TryApplyForce(Force force)
    {
        if (force > _forceLimit || force < Force.Zero - _forceLimit)
        {
            return false;
        }

        _point.ApplyForce(force);
        return true;
    }

    public SimulationResult SimulateDistance(Coordinate distance)
    {
        Coordinate currentPosition = Coordinate.Zero;
        Time currentTime = Time.Zero;

        while (currentPosition < distance)
        {
            Coordinate deltaPosition = _point.DoElementaryMovement();

            if (deltaPosition == Coordinate.Zero)
            {
                IErrorWriter writer = new ObjectStoppedWriter();
                return new SimulationResult.SimulationFailure(writer);
            }

            if (deltaPosition < Coordinate.Zero)
            {
                IErrorWriter writer = new ObjectMovedBackwardsWriter();
                return new SimulationResult.SimulationFailure(writer);
            }

            currentPosition += deltaPosition;
            currentTime += _point.SimulationPrecision;
        }

        return new SimulationResult.SimulationSuccess(currentTime);
    }
}
