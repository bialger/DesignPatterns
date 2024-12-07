using Itmo.ObjectOrientedProgramming.Lab4.CommandParser;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Xunit;

namespace Lab4.Tests;

public class ParsingTests
{
    [Fact]
    public void ShouldBeDisconnect_ParseArgumentsAndCreate_WhenParsedDisconnect()
    {
        // Arrange
        IQueryHandler iQueryHandler = new DisconnectQueryHandler();
        List<string> args = ["disconnect"];
        var parser = new CommonCommandParser(iQueryHandler);

        // Act
        CommandCreationResult commandCreationResult = parser.Parse(args);

        // Assert
        Assert.IsType<CommandCreationResult.Success>(commandCreationResult);
        Assert.IsType<DisconnectCommand>(((CommandCreationResult.Success)commandCreationResult).Command);
    }

    [Fact]
    public void ShouldParseNothing_ParseArgumentsAndCreate_WhenParsedNotDisconnect()
    {
        // Arrange
        IQueryHandler iQueryHandler = new DisconnectQueryHandler();
        List<string> args = ["discord"];
        var parser = new CommonCommandParser(iQueryHandler);

        // Act
        CommandCreationResult commandCreationResult = parser.Parse(args);

        // Assert
        Assert.IsType<CommandCreationResult.Failure>(commandCreationResult);
    }
}
