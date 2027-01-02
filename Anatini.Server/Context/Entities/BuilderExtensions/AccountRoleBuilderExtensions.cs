using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountRoleBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<AccountRole> userRoleBuilder)
        {
            userRoleBuilder.ToTable("account_roles");
            
            userRoleBuilder.HasKey(userRole => new { userRole.UserId, userRole.RoleId });

            userRoleBuilder.Property(userRole => userRole.UserId).Has(name: "account_id", order: 0);
            userRoleBuilder.Property(userRole => userRole.RoleId).Has(order: 1);

            userRoleBuilder.HasOneWithMany(userRole => userRole.Account, user => user.Roles, userRole => userRole.UserId, DeleteBehavior.Cascade).HasConstraintName("fk_account_roles_accounts_account_id");
            userRoleBuilder.HasOneWithMany(userRole => userRole.Role, user => user.AccountRoles, userRole => userRole.RoleId, DeleteBehavior.Cascade);
        }
    }
}
