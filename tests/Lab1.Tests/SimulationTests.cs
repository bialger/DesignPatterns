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

    [Theory]
    [MemberData(nameof(DataThird))]
    public void
        Simulate_ShouldSucceed_PowerSegmentUpToPermittedStationSpeedThenBasicSegmentThenStationThenBasicSegment(
            Train train,
            ForceSegment segmentForce,
            BasicSegment segmentBasic,
            Station station,
            BasicSegment secondSegment,
            Velocity routeLimit,
            Time wholeTime)
    {
        var parts = new List<IRoutePart>
        {
            segmentForce,
            segmentBasic,
            station,
            secondSegment,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);

        Assert.True(result is SimulationResult.SimulationSuccess);
        Assert.Equal(wholeTime, ((SimulationResult.SimulationSuccess)result).SimulationTime);
    }

    [Theory]
    [MemberData(nameof(DataFourth))]
    public void
        Simulate_ShouldFail_PowerSegmentMoreThanPermittedStationSpeedThenStationThenBasicSegment(
            Train train,
            ForceSegment segmentForce,
            Station station,
            BasicSegment secondBasic,
            Velocity routeLimit)
    {
        var parts = new List<IRoutePart>
        {
            segmentForce,
            station,
            secondBasic,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);

        Assert.True(result is SimulationResult.SimulationFailure);
        Assert.True(((SimulationResult.SimulationFailure)result).ErrorWriter is SpeedLimitViolatedWriter);
    }

    [Theory]
    [MemberData(nameof(DataFifth))]
    public void
        Simulate_ShouldFail_PowerSegmentMoreThanPermittedRouteSpeedNotStationThenBasicSegmentThenStationThenBasicSegment(
            Train train,
            ForceSegment segmentForce,
            BasicSegment segmentBasic,
            Station station,
            BasicSegment secondBasic,
            Velocity routeLimit)
    {
        var parts = new List<IRoutePart>
        {
            segmentForce,
            segmentBasic,
            station,
            secondBasic,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);

        Assert.True(result is SimulationResult.SimulationFailure);
        Assert.True(((SimulationResult.SimulationFailure)result).ErrorWriter is SpeedLimitViolatedWriter);
    }

    [Theory]
    [MemberData(nameof(DataSixth))]
    public void
        Simulate_ShouldSucceed_MultipleAccelerationsAndDecelerations(
            Train train,
            ForceSegment accelerateFirst,
            BasicSegment firstBasic,
            ForceSegment decelerateFirst,
            Station station,
            BasicSegment secondBasic,
            ForceSegment accelerateSecond,
            BasicSegment thirdBasic,
            ForceSegment decelerateSecond,
            Velocity routeLimit,
            Time wholeTime)
    {
        var parts = new List<IRoutePart>
        {
            accelerateFirst,
            firstBasic,
            decelerateFirst,
            station,
            secondBasic,
            accelerateSecond,
            thirdBasic,
            decelerateSecond,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);

        Assert.True(result is SimulationResult.SimulationSuccess);
        Assert.Equal(wholeTime, ((SimulationResult.SimulationSuccess)result).SimulationTime);
    }

    [Theory]
    [MemberData(nameof(DataSeventh))]
    public void Simulate_ShouldFail_BasicSegment(Train train, BasicSegment segmentBasic, Velocity routeLimit)
    {
        var parts = new List<IRoutePart>
        {
            segmentBasic,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);

        Assert.True(result is SimulationResult.SimulationFailure);
        Assert.True(((SimulationResult.SimulationFailure)result).ErrorWriter is ObjectStoppedWriter);
    }

    [Theory]
    [MemberData(nameof(DataEighth))]
    public void Simulate_ShouldFail_ForceSegmentsAccelerateThenDecelerate(
        Train train,
        ForceSegment firstForce,
        ForceSegment secondForce,
        Velocity routeLimit)
    {
        var parts = new List<IRoutePart>
        {
            firstForce,
            secondForce,
        };
        var route = new Route(parts, routeLimit);

        SimulationResult result = route.Simulate(train);

        Assert.True(result is SimulationResult.SimulationFailure);
        Assert.True(((SimulationResult.SimulationFailure)result).ErrorWriter is ObjectStoppedWriter);
    }

    public static IEnumerable<object[]> DataFirst =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(140), Time.FromSiUnit(729),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(141.421), Time.FromSiUnit(721.256),
        ],
    ];

    public static IEnumerable<object[]> DataSecond =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(100),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(141.42),
        ],
    ];

    public static IEnumerable<object[]> DataThird =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            new Station(Velocity.FromKilometersTonsHours(504), Time.FromMinutes(10)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(140), Time.FromSiUnit(2044),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            new Station(Velocity.FromSiUnit(200), Time.FromMinutes(10)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(141.421), Time.FromSiUnit(2028.37),
        ],
    ];

    public static IEnumerable<object[]> DataFourth =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new Station(Velocity.FromKilometersTonsHours(300), Time.FromMinutes(10)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(140),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new Station(Velocity.FromSiUnit(141), Time.FromMinutes(10)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(141.421),
        ],
    ];

    public static IEnumerable<object[]> DataFifth =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            new Station(Velocity.FromKilometersTonsHours(504), Time.FromMinutes(10)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(100),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            new Station(Velocity.FromSiUnit(141.421), Time.FromMinutes(10)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(141.42),
        ],
    ];

    public static IEnumerable<object[]> DataSixth =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            new ForceSegment(Coordinate.FromSiUnit(1500), Force.FromSiUnit(-5e4)),
            new Station(Velocity.FromImperialUnit(145.41), Time.FromMinutes(15)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(10)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(500)),
            new ForceSegment(Coordinate.FromSiUnit(500), Force.FromSiUnit(-1e5)),
            Velocity.FromImperialUnit(257.25), Time.FromSiUnit(5037),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.01)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            new ForceSegment(Coordinate.FromSiUnit(1500), Force.FromSiUnit(-5e4)),
            new Station(Velocity.FromSiUnit(70.6), Time.FromMinutes(15)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(10)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(500)),
            new ForceSegment(Coordinate.FromSiUnit(500), Force.FromSiUnit(-1e5)),
            Velocity.FromSiUnit(122.4), Time.FromSiUnit(4952.05),
        ],
    ];

    public static IEnumerable<object[]> DataSeventh =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(100),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.001)),
            new BasicSegment(Coordinate.FromKilometersTonsHours(100)),
            Velocity.FromSiUnit(141.42),
        ],
    ];

    public static IEnumerable<object[]> DataEighth =>
    [
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(-2e5)),
            Velocity.FromSiUnit(100),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(10), Force.FromSiUnit(1e9), Time.FromSiUnit(0.01)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(1e5)),
            new ForceSegment(Coordinate.FromSiUnit(1000), Force.FromSiUnit(-2e5)),
            Velocity.FromSiUnit(100),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(100), Force.FromSiUnit(1e9), Time.FromSiUnit(1)),
            new ForceSegment(Coordinate.FromSiUnit(5000), Force.FromSiUnit(1e7)),
            new ForceSegment(Coordinate.FromSiUnit(5000), Force.FromSiUnit(-2e7)),
            Velocity.FromSiUnit(100),
        ],
        [
            new Train(Mass.FromKilometersTonsHours(100), Force.FromSiUnit(1e9), Time.FromSiUnit(0.01)),
            new ForceSegment(Coordinate.FromSiUnit(5000), Force.FromSiUnit(1e7)),
            new ForceSegment(Coordinate.FromSiUnit(5000), Force.FromSiUnit(-2e7)),
            Velocity.FromSiUnit(100),
        ],
    ];
}
