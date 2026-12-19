
namespace TwitterClone.Domain.Entities
{
    public class Message : BaseEntity
    {
        private Guid _senderId;
        private Guid _receiverId;
        private string _content = string.Empty;
        private bool _isRead;
        private DateTime _sentAt;
        public Message(Guid senderId, Guid receiverId, string content) : base(senderId)
        {
            _senderId = senderId;
            _receiverId = receiverId;
            _content = content;
            _sentAt = DateTime.UtcNow;
            _isRead = false;
        }
        public Message() : base(Guid.NewGuid())
        {
            
        }
        public User? Sender { get; private set; }
        public User? Receiver { get; private set; }
        public Guid SenderId { 
            get { return _senderId; } 
            set { _senderId = value; }
        }
        public Guid ReceiverId { 
            get { return _receiverId; }
            set { _receiverId = value; }
        }
        public string Content { 
            get { return _content; }
            set { _content = value; }
        }
        public DateTime SentAt { 
            get { return _sentAt; }
            set { _sentAt = value; }
        }
        public bool IsRead { 
            get { return _isRead; }
            set { _isRead = value; }
        }

        public void UpdateContent(string content)
        {
            _content = content;
        }
        public void MarkAsRead()
        {
            _isRead = true;
        }
        public override string DescribeRecord()
        {
            var baseRecord = base.DescribeRecord();
            return $"{baseRecord}, SenderId: {SenderId}, ReceiverId: {ReceiverId}, Content: {Content}, SentAt: {SentAt}, IsRead: {IsRead}";
        }
    }
}
