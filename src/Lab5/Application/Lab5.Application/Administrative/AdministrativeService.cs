using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Contracts.Administrative;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.Results;

namespace Lab5.Application.Administrative;

public class AdministrativeService : IAdministrativeService
{
    private readonly ISystemPasswordRepository _systemPasswordRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICurrentSystemPasswordService _currentSystemPasswordService;

    public AdministrativeService(
        ISystemPasswordRepository systemPasswordRepository,
        IAccountRepository accountRepository,
        ICurrentSystemPasswordService currentSystemPasswordService)
    {
        _systemPasswordRepository = systemPasswordRepository;
        _accountRepository = accountRepository;
        _currentSystemPasswordService = currentSystemPasswordService;
    }

    public AdminLoginResult Login(SystemPassword password)
    {
        if (_systemPasswordRepository.CheckSystemPassword(password) is false)
        {
            return new AdminLoginResult.Failure();
        }

        _currentSystemPasswordService.CurrentSystemPassword = password;

        return new AdminLoginResult.Success();
    }

    public void Logout()
    {
        _currentSystemPasswordService.CurrentSystemPassword = null;
    }

    public AccountCreationResult CreateAccount(int pin)
    {
        if (_currentSystemPasswordService.CurrentSystemPassword is null)
        {
            return new AccountCreationResult.AccessDenied();
        }

        long? accountId = _accountRepository.CreateAccount(pin);

        if (accountId is null)
        {
            return new AccountCreationResult.AccessDenied();
        }

        return new AccountCreationResult.Success(accountId.Value);
    }

    public SystemPasswordUpdateResult UpdateSystemPassword(SystemPassword newPassword)
    {
        if (_currentSystemPasswordService.CurrentSystemPassword is null)
        {
            return new SystemPasswordUpdateResult.AccessDenied();
        }

        _systemPasswordRepository.ChangeSystemPassword(newPassword);

        return new SystemPasswordUpdateResult.Success();
    }
}