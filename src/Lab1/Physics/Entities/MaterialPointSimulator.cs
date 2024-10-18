using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Entities;

public class MaterialPointSimulator
{
    private readonly Mass _mass;

    public MaterialPointSimulator(Mass mass, Time simulationPrecision)
    {
        _mass = mass;
        SimulationPrecision = simulationPrecision;
        PointVelocity = Velocity.Zero;
        PointAcceleration = Acceleration.Zero;
    }

    public Time SimulationPrecision { get; }

    public Velocity PointVelocity { get; private set; }

    public Acceleration PointAcceleration { get; private set; }

    public void ApplyForce(Force force)
    {
        PointAcceleration = force.DivideBy(_mass);
    }

    public Coordinate DoElementaryMovement()
    {
        PointVelocity += PointAcceleration.MultiplyBy(SimulationPrecision);
        return PointVelocity.MultiplyBy(SimulationPrecision);
    }
}
