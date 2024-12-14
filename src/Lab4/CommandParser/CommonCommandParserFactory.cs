using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.ConnectionQueryHandlers.ConnectQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.CopyFileQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.DeleteFileQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.MoveFileQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.ReadFileQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.FileQueryHandlers.RenameFileQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers.CreateDirectoryTreeQueryHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.TreeQueryHandlers.GoToDirectoryQueryHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.CommandParser;

public class CommonCommandParserFactory : ICommandParserFactory
{
    public ICommandParser Create()
    {
        IQueryHandler chain = new ConnectQueryHandler(new ConnectDirectoryQueryParametersHandler().AddNext(new ConnectTypeQueryParametersHandler()))
            .AddNext(new TreeQueryHandler())
            .AddNext(new CreateDirectoryTreeQueryHandler(new CreateDirectoryTreeDepthQueryParametersHandler()))
            .AddNext(new GoToDirectoryQueryHandler(new GoToDirectoryPathQueryParametersHandler()))
            .AddNext(new FileQueryHandler())
            .AddNext(new CopyFileQueryHandler(new CopyFileSourcePathQueryParametersHandler().AddNext(new CopyFileDestinationPathQueryParametersHandler())))
            .AddNext(new MoveFileQueryHandler(new MoveFileSourcePathQueryParametersHandler().AddNext(new MoveFileDestinationPathQueryParametersHandler())))
            .AddNext(new RenameFileQueryHandler(new RenameFileOldPathQueryParametersHandler().AddNext(new RenameFileNewNameQueryParametersHandler())))
            .AddNext(new DeleteFileQueryHandler(new DeleteFilePathQueryParametersHandler()))
            .AddNext(new ReadFileQueryHandler(new ReadFilePathQueryParametersHandler().AddNext(new ReadFileModeQueryParametersHandler())))
            .AddNext(new DisconnectQueryHandler());

        return new CommonCommandParser(chain);
    }
}