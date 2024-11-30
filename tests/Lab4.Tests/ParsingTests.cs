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
        ICommandHandler commandHandler = new DisconnectCommandHandler();
        List<string> args = ["disconnect"];
        ICommandParser parser = new CommonCommandParser.CommonCommandParserBuilder().AddHandler(commandHandler).Build();
        IEnumerable<ICommandBuilder> command = parser.Parse(args);
        Assert.IsType<DisconnectCommand.DisconnectCommandBuilder>(command.First());
    }

    [Fact]
    public void ShouldParseNothing_ParseArgumentsAndCreate_WhenParsedNotDisconnect()
    {
        ICommandHandler commandHandler = new DisconnectCommandHandler();
        List<string> args = ["discord"];
        ICommandParser parser = new CommonCommandParser.CommonCommandParserBuilder().AddHandler(commandHandler).Build();
        IEnumerable<ICommandBuilder> command = parser.Parse(args);
        Assert.Empty(command);
    }
}
