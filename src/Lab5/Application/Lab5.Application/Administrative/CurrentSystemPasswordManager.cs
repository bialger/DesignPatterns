using Lab5.Application.Contracts.Administrative;
using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Administrative;

public class CurrentSystemPasswordManager : ICurrentSystemPasswordService
{
    public SystemPassword? CurrentSystemPassword { get; set; }
}