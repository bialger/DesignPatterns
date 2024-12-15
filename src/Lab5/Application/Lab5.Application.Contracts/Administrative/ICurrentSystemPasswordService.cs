using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Contracts.Administrative;

public interface ICurrentSystemPasswordService
{
    SystemPassword? CurrentSystemPassword { get; set; }
}