namespace MessagingApp2.Controllers
{
    public class Messages
    {
        public int Id { get; set; }
        public string SenderUsername { get; set; }
        public string TargetUsername { get; set; }
        public string MessageContent {  get; set; }
        public DateTime SentAt { get; set; }
        public string Code { get; set; }

    }
}
