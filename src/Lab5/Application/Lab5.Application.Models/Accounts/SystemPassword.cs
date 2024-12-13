namespace Lab5.Application.Models.Accounts;

public record SystemPassword(string Password)
{
    public override string ToString()
    {
        return Password;
    }
}