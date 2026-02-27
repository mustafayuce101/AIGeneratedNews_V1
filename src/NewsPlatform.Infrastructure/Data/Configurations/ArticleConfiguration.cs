using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewsPlatform.Domain.Entities;

namespace NewsPlatform.Infrastructure.Data.Configurations;

public class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Slug).IsRequired().HasMaxLength(250);
        builder.Property(x => x.MetaTitle).HasMaxLength(70);
        builder.Property(x => x.MetaDescription).HasMaxLength(160);
        builder.Property(x => x.BodyHtml).HasColumnType("TEXT");

        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.PublishedAt);
        builder.HasIndex(x => x.CategoryId);

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Articles)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.FeaturedImage)
            .WithMany()
            .HasForeignKey(x => x.FeaturedImageId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.ArticleTags)
            .WithOne(x => x.Article)
            .HasForeignKey(x => x.ArticleId);

        builder.HasMany(x => x.Versions)
            .WithOne(x => x.Article)
            .HasForeignKey(x => x.ArticleId);

        builder.HasMany(x => x.LiveBlogEntries)
            .WithOne(x => x.Article)
            .HasForeignKey(x => x.ArticleId);
    }
}
