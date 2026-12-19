using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence.Configurations
{
    public class LikeConfiguration : IEntityTypeConfiguration<Like>
    {
        public void Configure(EntityTypeBuilder<Like> builder)
        {
            builder.ToTable("Likes");
            builder.HasKey(l => l.Id);

            builder.Property(l => l.UserId).IsRequired();
            builder.Property(l => l.TweetId).IsRequired();

            // A user can like many tweets.
            builder.HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .IsRequired();

            // A tweet can receive many likes.
            builder.HasOne(l => l.Tweet)
                .WithMany()
                .HasForeignKey(l => l.TweetId)
                .IsRequired();

            // A user can like a particular tweet only once.
            builder.HasIndex(l => new { l.UserId, l.TweetId }).IsUnique();
        }
    }
}
