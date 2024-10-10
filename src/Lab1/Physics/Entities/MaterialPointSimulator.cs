using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Entities;

public class MaterialPointSimulator
{
    private readonly Mass _mass;

    public Time SimulationPrecision { get; }

    private Velocity PointVelocity { get; set; }

    private Acceleration PointAcceleration { get; set; }

    public MaterialPointSimulator(Mass mass, Time simulationPrecision)
    {
        _mass = mass;
        SimulationPrecision = simulationPrecision;
        PointVelocity = Velocity.FromSiUnit(0);
        PointAcceleration = Acceleration.FromSiUnit(0);
    }

    public void ApplyForce(Force force)
    {
        PointAcceleration = force.DivideBy(_mass);
    }

    public Coordinate DoElementaryMovement()
    {
        UpdatePointVelocity();
        return PointVelocity.MultiplyBy(SimulationPrecision);
    }

    public Velocity GetPointVelocity()
    {
        return PointVelocity;
    }

    public Acceleration GetPointAcceleration()
    {
        return PointAcceleration;
    }

    private void UpdatePointVelocity()
    {
        PointVelocity += PointAcceleration.MultiplyBy(SimulationPrecision);
    }
}
