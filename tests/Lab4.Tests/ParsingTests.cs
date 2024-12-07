using Itmo.ObjectOrientedProgramming.Lab4.CommandParser;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers.ConnectQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.CommandParameters;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services.FileSystems;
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
        CommandParsingResult commandParsingResult = parser.Parse(args);

        // Assert
        Assert.IsType<CommandParsingResult.Success>(commandParsingResult);
        Assert.IsType<DisconnectCommand>(((CommandParsingResult.Success)commandParsingResult).Command);
    }

    [Fact]
    public void ShouldParseNothing_ParseArgumentsAndCreate_WhenParsedNotDisconnect()
    {
        // Arrange
        IQueryHandler iQueryHandler = new DisconnectQueryHandler();
        List<string> args = ["discord"];
        var parser = new CommonCommandParser(iQueryHandler);

        // Act
        CommandParsingResult commandParsingResult = parser.Parse(args);

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(commandParsingResult);
    }

    [Fact]
    public void ShouldBeConnect_ParseArgumentsAndCreate_WhenParsedConnect()
    {
        // Arrange
        var testParameters = new ConnectCommandParameters("path", new LocalFileSystem.Factory());
        var testCommand = new ConnectCommand(testParameters);
        IQueryHandler iQueryHandler =
            new ConnectQueryHandler(
                new ConnectDirectoryQueryParametersHandler().AddNext(new ConnectTypeQueryParametersHandler()));
        List<string> args = ["connect", "path", "-m", "local"];
        var parser = new CommonCommandParser(iQueryHandler);

        // Act
        CommandParsingResult commandParsingResult = parser.Parse(args);

        // Assert
        Assert.IsType<CommandParsingResult.Success>(commandParsingResult);
        Assert.IsType<ConnectCommand>(((CommandParsingResult.Success)commandParsingResult).Command);
        Assert.Equal(testCommand, (ConnectCommand)((CommandParsingResult.Success)commandParsingResult).Command);
    }
}
