using Anatini.Server.Utils;

namespace Anatini.Server.Context.Entities.Extensions
{
    public static class AccountEmailContextExtensions
    {
        public static AccountEmail AddAccountEmail(this ApplicationDbContext context, string email, string normalizedEmail)
        {
            var utcNow = DateTime.UtcNow;

            var accountEmail = new AccountEmail
            {
                Id = Guid.CreateVersion7(),
                Email = email,
                NormalizedEmail = normalizedEmail,
                ConfirmationCode = RandomHex.NextX8(),
                EmailConfirmed = false,
                CreatedAtUtc = utcNow,
                UpdatedAtUtc = utcNow
            };

            context.Add(accountEmail);

            return accountEmail;
        }
    }
}
