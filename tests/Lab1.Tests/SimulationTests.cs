using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;
using Xunit;

namespace Lab1.Tests;

public class SimulationTests
{
    [Theory]
    [MemberData(nameof(DataFirst))]
    public void Simulate_ShouldSucceed_PowerSegmentUpToPermittedSpeedThenBasicSegment(
        Train train,
        ForceSegment segmentForce,
        BasicSegment segmentBasic,
        Velocity routeLimit,
        Time wholeTime)
    {
        var parts = new List<IRoutePart>
        {
            segmentForce,
            segmentBasic,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);

        Assert.True(result is SimulationResult.SimulationSuccess);
        Assert.Equal(wholeTime, ((SimulationResult.SimulationSuccess)result).SimulationTime);
    }

    [Theory]
    [MemberData(nameof(DataSecond))]
    public void Simulate_ShouldFail_PowerSegmentMoreThanPermittedSpeedThenBasicSegment(
        Train train,
        ForceSegment segmentForce,
        BasicSegment segmentBasic,
        Velocity routeLimit)
    {
        var parts = new List<IRoutePart>
        {
            segmentForce,
            segmentBasic,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);

        Assert.True(result is SimulationResult.SimulationFailure);
        Assert.True(((SimulationResult.SimulationFailure)result).ErrorWriter is SpeedLimitViolatedWriter);
    }

    public static IEnumerable<object[]> DataFirst =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(140), Time.FromSiUnit(729)
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(141.421), Time.FromSiUnit(721.256)
        ]
    ];

    public static IEnumerable<object[]> DataSecond =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(100)
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(141.42)
        ],
    ];
}