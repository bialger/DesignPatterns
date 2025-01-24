// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Itmo.ObjectOrientedProgramming.Lab4.CommandParser;
using Itmo.ObjectOrientedProgramming.Lab4.CommandParser.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Models.Results;

namespace Lab4.Console;

public class Program
{
    private static ICommandParser? _parser = null;
    private static CommandExecutionContext _context = new();

    public static void Main(string[] args)
    {
        var parserFactory = new CommonCommandParserFactory();
        _parser = parserFactory.Create();
        _context = new CommandExecutionContext();

        System.Console.WriteLine(ParseAndExecute(string.Join(' ', args)));

        while (true)
        {
            System.Console.Write("Enter command: ");
            string? query = System.Console.ReadLine();

            if (query is null)
            {
                continue;
            }

            if (query == "exit")
            {
                break;
            }

            System.Console.WriteLine(ParseAndExecute(query));
        }
    }

    private static string ParseAndExecute(string query)
    {
        if (_parser is null)
        {
            return "Parser is not initialized";
        }

        CommandParsingResult commandParsingResult = _parser.Parse(query.Split(' '));

        if (commandParsingResult is CommandParsingResult.Failure failure)
        {
            return $"Command parsing failed: {failure.ErrorWriter.ErrorMessage}";
        }

        CommandExecutionResult? result = (commandParsingResult as CommandParsingResult.Success)?.Command.Execute(_context);

        if (result is CommandExecutionResult.Success success)
        {
            return success.Result;
        }

        return $"Command failed: {(result as CommandExecutionResult.Failure)?.ErrorWriter.Message}";
    }
}
