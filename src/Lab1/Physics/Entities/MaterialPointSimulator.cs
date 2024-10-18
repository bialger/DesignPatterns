using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Entities;

public class MaterialPointSimulator
{
    private readonly Mass _mass;
    private Acceleration _pointAcceleration;

    public MaterialPointSimulator(Mass mass, Time simulationPrecision)
    {
        _mass = mass;
        SimulationPrecision = simulationPrecision;
        _pointAcceleration = Acceleration.Zero;
        PointVelocity = Velocity.Zero;
    }

    public Time SimulationPrecision { get; }

    public Velocity PointVelocity { get; private set; }

    public void ApplyForce(Force force)
    {
        _pointAcceleration = force.DivideBy(_mass);
    }

    public Coordinate DoElementaryMovement()
    {
        PointVelocity += _pointAcceleration.MultiplyBy(SimulationPrecision);
        return PointVelocity.MultiplyBy(SimulationPrecision);
    }
}
