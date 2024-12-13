using Lab5.Application.Models.Account;

namespace Lab5.Application.Contracts.Administrative;

public interface ICurrentSystemPasswordService
{
    SystemPassword? SystemPassword { get; set; }
}