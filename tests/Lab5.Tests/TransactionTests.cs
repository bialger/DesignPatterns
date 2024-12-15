using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Accounts;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.Results;
using NSubstitute;
using Xunit;

namespace Lab5.Tests;

public class TransactionTests
{
    [Fact]
    public void Application_ShouldSucceed_WhenWithdrawCorrectAmount()
    {
        // Arrange
        var currentAccountManager = new CurrentAccountManager();
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IHistoryRepository historyRepository = Substitute.For<IHistoryRepository>();
        var accountService = new AccountService(accountRepository, historyRepository, currentAccountManager);
        currentAccountManager.CurrentAccount = new Account(1, 1234, 150);

        // Act
        AccountTransactionResult result = accountService.Withdraw(50);

        // Assert
        Assert.IsType<AccountTransactionResult.Success>(result);
        accountRepository.Received().UpdateBalanceById(1, 100);
        historyRepository.Received().AddOperation(Arg.Is<AccountOperation>(op =>
            op.AccountId == 1 && op.OperationType == AccountOperationType.Withdraw && op.Amount.Equals(-50)));
    }

    [Fact]
    public void Application_ShouldFail_WhenWithdrawIncorrectAmount()
    {
        // Arrange
        var currentAccountManager = new CurrentAccountManager();
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IHistoryRepository historyRepository = Substitute.For<IHistoryRepository>();
        var accountService = new AccountService(accountRepository, historyRepository, currentAccountManager);
        currentAccountManager.CurrentAccount = new Account(1, 1234, 150);

        // Act
        AccountTransactionResult result = accountService.Withdraw(200);

        // Assert
        Assert.IsType<AccountTransactionResult.InsufficientFunds>(result);
        accountRepository.DidNotReceive().UpdateBalanceById(Arg.Any<long>(), Arg.Any<double>());
        historyRepository.DidNotReceive().AddOperation(Arg.Any<AccountOperation>());
    }

    [Fact]
    public void Application_ShouldSucceed_WhenDeposit()
    {
        // Arrange
        var currentAccountManager = new CurrentAccountManager();
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        IHistoryRepository historyRepository = Substitute.For<IHistoryRepository>();
        var accountService = new AccountService(accountRepository, historyRepository, currentAccountManager);
        currentAccountManager.CurrentAccount = new Account(1, 1234, 0);

        // Act
        AccountTransactionResult result = accountService.Deposit(50);

        // Assert
        Assert.IsType<AccountTransactionResult.Success>(result);
        accountRepository.Received().UpdateBalanceById(1, 50);
        historyRepository.Received().AddOperation(Arg.Is<AccountOperation>(op =>
            op.AccountId == 1 && op.OperationType == AccountOperationType.Deposit && op.Amount.Equals(50)));
    }
}