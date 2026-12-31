using Anatini.Server.Context.Entities;
using Anatini.Server.Context.Entities.BuilderExtensions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<Account, ApplicationRole, Guid, AccountClaim, AccountRole, AccountLogin, ApplicationRoleClaim, AccountToken>(options)
    {
        public IQueryable<Account> Accounts => Users;
        public DbSet<AccountEmail> AccountEmails { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<AccountProfileRelationship> AccountProfileRelationships { get; set; }
        public DbSet<ProfileProfileRelationship> ProfileProfileRelationships { get; set; }
        public DbSet<ProfileContentRelationship> ProfileContentRelationships { get; set; }

        public DbSet<Profile> Profiles { get; set; }
        public DbSet<ProfileHandle> ProfileHandles { get; set; }
        public DbSet<ProfileImage> ProfileImages { get; set; }
        public DbSet<ProfileClaim> ProfileClaims { get; set; }

        public DbSet<User> UserProfiles { get; set; }
        public DbSet<Space> Spaces { get; set; }

        public DbSet<Content> Contents { get; set; }
        public DbSet<ContentImage> ContentImages { get; set; }

        public DbSet<Note> Notes { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<ArticleVersion> ArticleVersions { get; set; }
        public DbSet<Work> Works { get; set; }
        public DbSet<WorkVersion> WorkVersions { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventOccurrence> EventOccurrences { get; set; }

        public DbSet<EventException> EventExceptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>().Configure();
            modelBuilder.Entity<AccountEmail>().Configure();
            modelBuilder.Entity<AccountClaim>().Configure();
            modelBuilder.Entity<AccountLogin>().Configure();
            modelBuilder.Entity<AccountToken>().Configure();
            modelBuilder.Entity<AccountRole>().Configure();
            modelBuilder.Entity<AccountProfileRelationship>().Configure();
            modelBuilder.Entity<ProfileProfileRelationship>().Configure();
            modelBuilder.Entity<ProfileContentRelationship>().Configure();

            modelBuilder.Entity<ApplicationRoleClaim>().Configure();
            modelBuilder.Entity<ApplicationRole>().Configure();

            modelBuilder.Entity<Profile>().Configure();
            modelBuilder.Entity<ProfileHandle>().Configure();
            modelBuilder.Entity<ProfileImage>().Configure();
            modelBuilder.Entity<ProfileSetting>().Configure();
            modelBuilder.Entity<ProfileClaim>().Configure();

            modelBuilder.Entity<User>().Configure();
            modelBuilder.Entity<Space>().Configure();

            modelBuilder.Entity<Content>().Configure();
            modelBuilder.Entity<ContentImage>().Configure();

            modelBuilder.Entity<Note>().Configure();
            modelBuilder.Entity<Article>().Configure();
            modelBuilder.Entity<ArticleVersion>().Configure();
            modelBuilder.Entity<Work>().Configure();
            modelBuilder.Entity<WorkVersion>().Configure();
            modelBuilder.Entity<Event>().Configure();
            modelBuilder.Entity<EventOccurrence>().Configure();

            modelBuilder.Entity<EventException>().Configure();

            modelBuilder.Entity<Log>().Configure();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var utcNow = DateTime.UtcNow;

            //var entries = ChangeTracker.Entries().Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);
            var entries = ChangeTracker.Entries().Where(e => e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                // TODO do I want to do anything similar with the new Postgres database?
                //entry.Property("").CurrentValue = Guid.NewGuid();
                //entry.Property("ETag").CurrentValue = Guid.NewGuid();
                //entry.Property("UpdatedOn").CurrentValue = utcNow;

                //
                //if (entry.State == EntityState.Added)
                //{
                //    entry.Property("CreatedOn").CurrentValue = now;
                //}
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }

    public static class EntityTypeBuilderExtensions
    {
        public static string GetColumnName(this EntityTypeBuilder entityTypeBuilder, string name)
        {
            return entityTypeBuilder.Metadata.FindProperty(name)!.GetColumnName();
        }
    }
}
