namespace TwitterClone.Domain.Entities
{
    public class Like : BaseEntity
    {
        private Guid _userId;
        private Guid _tweetId;

        public Like() : base(Guid.NewGuid())
        {
            
        }
        public User? User { get; private set; }
        public Tweet? Tweet { get; private set; }
        public Guid UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }
        public Guid TweetId
        {
            get { return _tweetId; }
            set { _tweetId = value; }
        }
        public Like(Guid userId, Guid tweetId) : base(userId)
        {
            _userId = userId;
            _tweetId = tweetId;
        }
        public override string DescribeRecord()
        {
            var baseRecord = base.DescribeRecord();
            return $"{baseRecord}, UserId: {UserId}, TweetId: {TweetId}";
        }
    }
}
