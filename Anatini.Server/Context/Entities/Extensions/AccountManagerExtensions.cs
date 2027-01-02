using Microsoft.AspNetCore.Identity;

namespace Anatini.Server.Context.Entities.Extensions
{
    public static class AccountManagerExtensions
    {
        public static async Task<(IdentityResult, Account)> AddAccountAsync(this UserManager<Account> accountManager, string password, AccountEmail accountEmail)
        {
            var accountId = Guid.CreateVersion7();
            var utcNow = DateTime.UtcNow;

            accountEmail.ConfirmationCode = null;
            accountEmail.EmailConfirmed = true;

            var account = new Account
            {
                Id = accountId,
                Email = accountEmail.Email,
                UserName = accountEmail.Email,
                Emails = [accountEmail],
                CreatedAtUtc = utcNow,
                UpdatedAtUtc = utcNow
            };

            account.PasswordHash = accountManager.PasswordHasher.HashPassword(account, password);

            var identityResult = await accountManager.CreateAsync(account);

            return (identityResult, account);
        }
    }
}
