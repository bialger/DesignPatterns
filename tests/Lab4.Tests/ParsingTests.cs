using Itmo.ObjectOrientedProgramming.Lab4.CommandParser;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionCommandHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Xunit;

namespace Lab4.Tests;

public class ParsingTests
{
    [Fact]
    public void ShouldBeEqual_ParseArgumentsAndCreate_WhenParsedDisconnect()
    {
        // Arrange
        ICommandHandler commandHandler = new DisconnectCommandHandler();
        List<string> args = ["disconnect"];
        var parser = new CommonCommandParser(commandHandler);

        // Act
        ICommand? command = parser.Parse(args);

        // Assert
        Assert.IsType<DisconnectCommand.DisconnectCommandBuilder>(command);
    }

    [Fact]
    public void ShouldParseNothing_ParseArgumentsAndCreate_WhenParsedNotDisconnect()
    {
        // Arrange
        ICommandHandler commandHandler = new DisconnectCommandHandler();
        List<string> args = ["discord"];
        var parser = new CommonCommandParser(commandHandler);

        // Act
        ICommand? command = parser.Parse(args);

        // Assert
        Assert.Null(command);
    }
}
