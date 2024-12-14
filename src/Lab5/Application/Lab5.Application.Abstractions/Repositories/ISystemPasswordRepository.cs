using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Abstractions.Repositories;

public interface ISystemPasswordRepository
{
    bool CheckSystemPassword(SystemPassword password);

    void ChangeSystemPassword(SystemPassword password);
}