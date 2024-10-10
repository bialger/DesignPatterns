using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Physics.Entities;

public class MaterialPointSimulator
{
    private readonly Mass _mass;
    private readonly Time _simulationPrecision;

    private Velocity PointVelocity { get; set; }

    private Acceleration PointAcceleration { get; set; }

    public MaterialPointSimulator(Mass mass, Time simulationPrecision)
    {
        _mass = mass;
        _simulationPrecision = simulationPrecision;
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
        return PointVelocity.MultiplyBy(_simulationPrecision);
    }

    private void UpdatePointVelocity()
    {
        PointVelocity += PointAcceleration.MultiplyBy(_simulationPrecision);
    }
}
