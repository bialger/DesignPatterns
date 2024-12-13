using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Models.Results;

public abstract record HistoryViewResult
{
    private HistoryViewResult() { }

    public sealed record Success(IEnumerable<AccountOperation> Entries) : HistoryViewResult;

    public sealed record AccessDenied() : HistoryViewResult;
}