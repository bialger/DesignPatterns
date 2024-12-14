using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.Results;

namespace Lab5.Application.Contracts.Administrative;

public interface IAdministrativeService
{
    AdminLoginResult Login(SystemPassword password);

    void Logout();

    AccountCreationResult CreateAccount(int pin);

    SystemPasswordUpdateResult UpdateSystemPassword(SystemPassword newPassword);
}