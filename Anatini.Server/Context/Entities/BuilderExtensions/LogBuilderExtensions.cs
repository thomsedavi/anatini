using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class LogBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<Log> logBuilder)
        {
            logBuilder.ToTable("logs");

            logBuilder.HasKey(log => log.Id);

            logBuilder.Property(log => log.Id).Has(order: 0);
            logBuilder.Property(log => log.AccountId).Has(order: 1);
            logBuilder.Property(log => log.ProfileId).Has(order: 2);
            logBuilder.Property(log => log.EventType).Has(order: 3);
            logBuilder.Property(log => log.IPAddress)!.Has(maxLength: 256, order: 4);
            logBuilder.Property(log => log.UserAgent)!.Has(maxLength: 256, order: 5);
            logBuilder.Property(log => log.MetaData).Has(order: 6).HasConversion();
            logBuilder.Property(log => log.CreatedAtUtc).Has(order: 7);

            logBuilder.HasOneWithMany(log => log.Account, account => account.Logs, log => log.AccountId, DeleteBehavior.Restrict, required: false).HasConstraintName("fk_logs_accounts_account_id");
            logBuilder.HasOneWithMany(log => log.Profile, profile => profile.Logs, log => log.ProfileId, DeleteBehavior.Restrict, required: false);

            logBuilder.HasIndex(log => log.EventType);
            logBuilder.HasIndex(log => log.CreatedAtUtc);
        }
    }
}
