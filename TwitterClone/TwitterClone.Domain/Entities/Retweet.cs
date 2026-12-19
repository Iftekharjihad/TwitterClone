
namespace TwitterClone.Domain.Entities
{
    public class Retweet : BaseEntity
    {
        private Guid _userId;
        private Guid _tweetId;
        private string _comment;

        public Retweet() : base(Guid.NewGuid())
        {
            
        }
        public User? User { get; private set; }
        public Tweet? Tweet { get; private set; }
        public Guid UserId { 
            get { return _userId; }
            set { _userId = value; }
        }
        
        public Guid TweetId { 
            get { return _tweetId; }
            set { _tweetId = value; }
        }
        public string Comment { 
            get { return _comment; }
            set { _comment = value; }
        }
        public Retweet(Guid userId, Guid tweetId, string comment = "") : base(Guid.NewGuid())
        {
            _userId = userId;
            _tweetId = tweetId;
            _comment = comment;

        }
        public override string DescribeRecord()
        {
            var baseRecord = base.DescribeRecord();
            return $"{baseRecord}, UserId: {UserId}, TweetId: {TweetId}, Comment: {Comment}";
        }
    }
}
