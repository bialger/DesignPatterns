using Itmo.ObjectOrientedProgramming.Lab4.CommandParser;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Xunit;

namespace Lab4.Tests;

public class ParsingTests
{
    [Fact]
    public void ShouldBeEqual_ParseArgumentsAndCreate_WhenParsedDisconnect()
    {
        // Arrange
        IQueryHandler iQueryHandler = new DisconnectQueryHandler();
        List<string> args = ["disconnect"];
        var parser = new CommonCommandParser(iQueryHandler);

        // Act
        ICommand? command = parser.Parse(args);

        // Assert
        Assert.IsType<DisconnectCommand>(command);
    }

    [Fact]
    public void ShouldParseNothing_ParseArgumentsAndCreate_WhenParsedNotDisconnect()
    {
        // Arrange
        IQueryHandler iQueryHandler = new DisconnectQueryHandler();
        List<string> args = ["discord"];
        var parser = new CommonCommandParser(iQueryHandler);

        // Act
        ICommand? command = parser.Parse(args);

        // Assert
        Assert.Null(command);
    }
}
