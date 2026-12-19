using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence.Configurations
{
    public class RetweetConfiguration : IEntityTypeConfiguration<Retweet>
    {
        public void Configure(EntityTypeBuilder<Retweet> builder)
        {
            builder.ToTable("retweets");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.UserId).IsRequired();
            builder.Property(r => r.TweetId).IsRequired();

            builder.Property(r => r.Comment)
                .HasMaxLength(200)
                .IsRequired();

            // The User who retweeted.
            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .IsRequired();

            // The Original tweet being retweeted.
            builder.HasOne(r => r.Tweet)
                .WithMany()
                .HasForeignKey(r => r.TweetId)
                .IsRequired();

            // Prevent duplicate retweets by the same user.
            builder.HasIndex(r => new {r.UserId, r.TweetId}).IsUnique();
        }
    }
}
