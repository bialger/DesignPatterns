// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Itmo.ObjectOrientedProgramming.Lab4.CommandParser;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4;

public class Program
{
    private static ICommandParser? _parser = null;
    private static CommandExecutionContext _context = new();

    public static void Main(string[] args)
    {
        var parserFactory = new CommonCommandParserFactory();
        _parser = parserFactory.Create();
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

        CommandCreationResult commandCreationResult = _parser.Parse(query.Split(' '));

        if (commandCreationResult is CommandCreationResult.Failure failure)
        {
            return $"Command parsing failed: {failure.ErrorWriter.ErrorMessage}";
        }

        CommandExecutionResult? result = (commandCreationResult as CommandCreationResult.Success)?.Command.Execute(_context);

        if (result is CommandExecutionResult.Success success)
        {
            return success.Result;
        }

        return $"Command failed: {(result as CommandExecutionResult.Failure)?.ErrorWriter.Message}";
    }
}
