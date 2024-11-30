namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemExplorer.Services;

public class OutputFormatter
{
    private readonly string _lineMiddleTurn;
    private readonly string _lineDownTurn;
    private readonly string _horizontalIndentation;
    private readonly string _directoryPrefix;
    private readonly string _filePrefix;

    private OutputFormatter(
        string lineMiddleTurn,
        string lineDownTurn,
        string horizontalIndentation,
        string directoryPrefix,
        string filePrefix)
    {
        _lineMiddleTurn = lineMiddleTurn;
        _lineDownTurn = lineDownTurn;
        _horizontalIndentation = horizontalIndentation;
        _directoryPrefix = directoryPrefix;
        _filePrefix = filePrefix;
    }

    public string FormatDirectory(string name, int level, int maxLevel)
    {
        if (level > maxLevel || level < 0) return string.Empty;

        return FormatPath(name, level == maxLevel ? _lineDownTurn : _lineMiddleTurn, _directoryPrefix, level);
    }

    public string FormatFile(string name, int level, int maxLevel)
    {
        if (level > maxLevel || level < 0) return string.Empty;

        return FormatPath(name, level == maxLevel ? _lineDownTurn : _lineMiddleTurn, _filePrefix, level);
    }

    private string FormatPath(string path, string prefix, string typePrefix, int level)
    {
        if (level == 0) return $"{typePrefix} {path}";

        string indent = string.Join(_horizontalIndentation, Enumerable.Repeat(string.Empty, level - 1));
        return $"{prefix}{indent}{typePrefix} {path}";
    }

    public class OutputFormatterBuilder
    {
        private string _lineMiddleTurn = "├─";
        private string _lineDownTurn = "└─";
        private string _horizontalIndentation = "──";
        private string _directoryPrefix = "📁";
        private string _filePrefix = "📄";

        public OutputFormatterBuilder() { }

        public OutputFormatterBuilder WithLineMiddleTurn(string lineMiddleTurn)
        {
            _lineMiddleTurn = lineMiddleTurn;
            return this;
        }

        public OutputFormatterBuilder WithLineDownTurn(string lineDownTurn)
        {
            _lineDownTurn = lineDownTurn;
            return this;
        }

        public OutputFormatterBuilder WithHorizontalIndentation(string horizontalIndentation)
        {
            _horizontalIndentation = horizontalIndentation;
            return this;
        }

        public OutputFormatterBuilder WithDirectoryPrefix(string directoryPrefix)
        {
            _directoryPrefix = directoryPrefix;
            return this;
        }

        public OutputFormatterBuilder WithFilePrefix(string filePrefix)
        {
            _filePrefix = filePrefix;
            return this;
        }

        public OutputFormatter Build()
        {
            return new OutputFormatter(
                _lineMiddleTurn,
                _lineDownTurn,
                _horizontalIndentation,
                _directoryPrefix,
                _filePrefix);
        }
    }
}
