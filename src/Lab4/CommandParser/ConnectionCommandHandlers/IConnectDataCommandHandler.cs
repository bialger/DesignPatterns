using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionCommandHandlers;

public interface IConnectDataCommandHandler
{
    IConnectDataCommandHandler AddNext(IConnectDataCommandHandler handler);

    ConnectCommand.ConnectCommandBuilder? Handle(IEnumerator<string> arguments, ConnectCommand.ConnectCommandBuilder builder);
}