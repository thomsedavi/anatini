using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountRoleBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<AccountRole> userRoleBuilder)
        {
            userRoleBuilder.ToTable("account_roles");

            userRoleBuilder.HasKey(userRole => new { userRole.AccountId, userRole.RoleId });

            userRoleBuilder.Property(userRole => userRole.AccountId).Has(name: "account_id", order: 0);
            userRoleBuilder.Property(userRole => userRole.RoleId).Has(order: 1);

            userRoleBuilder.HasOneWithMany(userRole => userRole.Account, user => user.Roles, userRole => userRole.AccountId, DeleteBehavior.Cascade);
            userRoleBuilder.HasOneWithMany(userRole => userRole.Role, user => user.AccountRoles, userRole => userRole.RoleId, DeleteBehavior.Cascade);
        }
    }
}
