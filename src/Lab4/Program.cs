// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Itmo.ObjectOrientedProgramming.Lab4.CommandParser;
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
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Entities.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4;

public class Program
{
    private static CommonCommandParser? _parser = null;
    private static CommandExecutionContext _context = new();

    public static void Main(string[] args)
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

        _parser = new CommonCommandParser(chain);
        _context = new CommandExecutionContext();

        Console.WriteLine(ParseAndExecute(string.Join(' ', args)));

        while (true)
        {
            Console.Write("Enter command: ");
            string? query = Console.ReadLine();

            if (query is null)
            {
                continue;
            }

            if (query == "exit")
            {
                break;
            }

            Console.WriteLine(ParseAndExecute(query));
        }
    }

    private static string ParseAndExecute(string query)
    {
        if (_parser is null)
        {
            return "Parser is not initialized";
        }

        ICommand? command = _parser.Parse(query.Split(' '));

        if (command is null)
        {
            return "Invalid command";
        }

        CommandExecutionResult result = command.Execute(_context);

        if (result is CommandExecutionResult.Success success)
        {
            return success.Result;
        }

        return $"Command failed: {(result as CommandExecutionResult.Failure)?.ErrorWriter.Message}";
    }
}
