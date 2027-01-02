using Anatini.Server.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ContentBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<Content> contentBuilder)
        {

            var parentId = contentBuilder.GetColumnName(nameof(Content.ParentId));
            var profileId = contentBuilder.GetColumnName(nameof(Content.ProfileId));
            var type = contentBuilder.GetColumnName(nameof(Content.Type));
            var status = contentBuilder.GetColumnName(nameof(Content.Status));
            var publishedAtUtc = contentBuilder.GetColumnName(nameof(Content.PublishedAtUtc));

            var publishedStatus = (int)Status.Published;
            var noteType = (int)ContentType.Note;
            var articleType = (int)ContentType.Article;
            var articleVersionType = (int)ContentType.ArticleVersion;
            var workType = (int)ContentType.Work;
            var workVersionType = (int)ContentType.WorkVersion;
            var eventType = (int)ContentType.Event;
            var eventOccurrenceType = (int)ContentType.EventOccurrence;

            contentBuilder.ToTable("contents", tableBuilder => {
                tableBuilder.HasCheckConstraint("ck_contents_article_versions_check", $"{type} <> {articleVersionType} OR {parentId} IS NOT NULL");
                tableBuilder.HasCheckConstraint("ck_contents_work_versions_check", $"{type} <> {workVersionType} OR {parentId} IS NOT NULL");
                tableBuilder.HasCheckConstraint("ck_contents_event_occurrences_check", $"{type} <> {eventOccurrenceType} OR {parentId} IS NOT NULL");
            });

            contentBuilder.HasKey(content => content.Id);

            contentBuilder.Property(content => content.Id).Has(order: 0);
            contentBuilder.Property(content => content.ProfileId).Has(order: 1);
            contentBuilder.Property(content => content.ParentId).Has(order: 2);
            contentBuilder.Property(content => content.ActiveChildId).Has(order: 3);
            contentBuilder.Property(content => content.Type).Has(order: 4);
            contentBuilder.Property(content => content.Handle)!.Has(maxLength: 256, order: 5);
            contentBuilder.Property(content => content.Title).Has(maxLength: 256, order: 6);
            contentBuilder.Property(content => content.Body)!.Has(order: 7);
            contentBuilder.Property(content => content.Status).Has(order: 8);
            contentBuilder.Property(content => content.Visibility).Has(order: 9);
            contentBuilder.Property(content => content.PublishedAtUtc).Has(order: 10);
            contentBuilder.Property(content => content.TimeZoneId)!.Has(order: 11);
            contentBuilder.Property(content => content.Version).Has(order: 12);
            contentBuilder.Property(content => content.ConcurrencyStamp)!.Has(order: 13).IsConcurrencyToken();
            contentBuilder.Property(content => content.SearchVector)!.Has(order: 14);
            contentBuilder.Property(content => content.CreatedAtUtc).Has(order: 15);
            contentBuilder.Property(content => content.UpdatedAtUtc).Has(order: 16);

            contentBuilder.HasOneWithMany(content => content.Profile, profile => profile.Contents, content => content.ProfileId, DeleteBehavior.Restrict);
            contentBuilder.HasOneWithMany(content => content.Parent, content => content.Children, content => content.ParentId, DeleteBehavior.Cascade, required: false);

            contentBuilder.HasIndex(content => new { content.ProfileId, content.Handle }, "ix_notes_profile_id_handle").IsUnique().HasFilter($"{type} = {noteType}").HasDatabaseName("ix_notes_profile_id_handle");
            contentBuilder.HasIndex(content => new { content.ProfileId, content.Handle }, "ix_articles_profile_id_handle").IsUnique().HasFilter($"{type} = {articleType}").HasDatabaseName("ix_articles_profile_id_handle");
            contentBuilder.HasIndex(content => new { content.ProfileId, content.ParentId, content.Handle }, "ix_article_versions_profile_id_parent_id_handle").IsUnique().HasFilter($"{type} = {articleVersionType}").HasDatabaseName("ix_article_versions_profile_id_parent_id_handle");
            contentBuilder.HasIndex(content => new { content.ProfileId, content.Handle }, "ix_works_profile_id_handle").IsUnique().HasFilter($"{type} = {workType}").HasDatabaseName("ix_works_profile_id_handle");
            contentBuilder.HasIndex(content => new { content.ProfileId, content.ParentId, content.Handle }, "ix_work_versions_profile_id_parent_id_handle").IsUnique().HasFilter($"{type} = {workVersionType}").HasDatabaseName("ix_work_versions_profile_id_parent_id_handle");
            contentBuilder.HasIndex(content => new { content.ProfileId, content.Handle }, "ix_events_profile_id_handle").IsUnique().HasFilter($"{type} = {eventType}").HasDatabaseName("ix_events_profile_id_handle");
            contentBuilder.HasIndex(content => new { content.ProfileId, content.ParentId, content.Handle }, "ix_event_occurrences_profile_id_parent_id_handle").IsUnique().HasFilter($"{type} = {eventOccurrenceType}").HasDatabaseName("ix_event_occurrences_profile_id_parent_id_handle");
            contentBuilder.HasIndex(content => content.PublishedAtUtc).HasFilter($"{publishedAtUtc} IS NOT NULL AND {status} = {publishedStatus}").HasDatabaseName("ix_published_contents_date_utc");
            contentBuilder.HasIndex(content => content.Title).HasFilter($"{type} = {workType} AND {status} = {publishedStatus}").HasDatabaseName("ix_published_works_title");

            contentBuilder.HasGeneratedTsVectorColumn(content => content.SearchVector, "english", content => new { content.Title, content.Body }).HasIndex(content => content.SearchVector).HasMethod("GIN");
        }
    }
}
