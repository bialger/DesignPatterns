using Itmo.ObjectOrientedProgramming.Lab1.Physics.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Services;
using Xunit;
using Xunit.Abstractions;

namespace Lab1.Tests;

public class SimulationTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public SimulationTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Theory]
    [MemberData(nameof(DataFirst))]
    public void Simulate_ShouldSucceed_PowerSegmentUpToPermittedSpeedThenBasicSegment(Train train, ForceSegment segmentForce, BasicSegment segmentBasic, Velocity routeLimit, Time wholeTime)
    {
        var parts = new List<IRoutePart>
        {
            segmentForce,
            segmentBasic,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);
        if (result is SimulationResult.SimulationFailure failure)
        {
            _testOutputHelper.WriteLine(failure.ErrorWriter.GetErrorMessage());
        }

        Assert.True(result is SimulationResult.SimulationSuccess);
        Assert.Equal(wholeTime, ((SimulationResult.SimulationSuccess)result).SimulationTime);
    }

    public static IEnumerable<object[]> DataFirst =>
        [
            [new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
                 new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
                 new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
                 Velocity.FromSiUnit(1420), Time.FromSiUnit(142)],
            [new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
                new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
                new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
                Velocity.FromSiUnit(1421.27), Time.FromSiUnit(142.127)],
        ];
}