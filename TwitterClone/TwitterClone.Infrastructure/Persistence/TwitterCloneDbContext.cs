using Microsoft.EntityFrameworkCore;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence
{
    public class TwitterCloneDbContext : DbContext
    {
        public TwitterCloneDbContext(DbContextOptions<TwitterCloneDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users => Set<User>();
        public DbSet<Tweet> Tweets => Set<Tweet>();
        public DbSet<Like> Likes => Set<Like>();
        public DbSet<Follow> Follows => Set<Follow>();
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
        public DbSet<Retweet> Retweets => Set<Retweet>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Message> Messages => Set<Message>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TwitterCloneDbContext).Assembly);

            // Notification inheritance
            modelBuilder.Entity<Notification>()
                .HasDiscriminator(n => n.Type)
                .HasValue<CommentNotification>("Comment")
                .HasValue<FriendRequestNotification>("FriendRequest")
                .HasValue<LikeNotification>("Like")
                .HasValue<MentionNotification>("Mention")
                .HasValue<SystemNotification>("System");
        }
    }
}
