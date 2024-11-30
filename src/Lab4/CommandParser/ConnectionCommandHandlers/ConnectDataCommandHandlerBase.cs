using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionCommandHandlers;

public abstract class ConnectDataCommandHandlerBase : IConnectDataCommandHandler
{
    protected IConnectDataCommandHandler? NextHandler { get; private set; }

    public IConnectDataCommandHandler AddNext(IConnectDataCommandHandler handler)
    {
        if (NextHandler is null)
        {
            NextHandler = handler;
        }
        else
        {
            NextHandler.AddNext(handler);
        }

        return this;
    }

    public abstract ConnectCommand.ConnectCommandBuilder? Handle(
        IEnumerator<string> arguments,
        ConnectCommand.ConnectCommandBuilder builder);
}