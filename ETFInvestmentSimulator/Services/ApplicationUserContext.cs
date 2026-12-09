using ETFInvestmentSimulator.Models;

namespace ETFInvestmentSimulator.Services;

public static class ApplicationUserContext
{
    public static User? CurrentUser { get; private set; }

    public static void SetDefaultUser(User user)
    {
        CurrentUser = user;
    }
}
