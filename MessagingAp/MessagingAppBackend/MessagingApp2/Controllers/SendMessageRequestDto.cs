namespace MessagingApp2.Controllers
{
    public class SendMessageRequestDto
    {
        public string TargetUsername { get; set; }
        public string  MessageContent { get; set; }
        public string Code { get; set; }
    }
}
