using Microsoft.AspNetCore.Mvc;

namespace MessagingApp2.Controllers
{
    [ApiController]
    [Route("Message")]
    public class MessageController: ControllerBase
    {
        static List<Messages> AllMessages = new List<Messages>();

        [HttpPost("SendMessage")]
        public IActionResult SendingMessage([FromBody] SendMessageRequestDto requestDto)
        {
            var SenderUsername = GetUserByCode(requestDto.Code);

            if (SenderUsername == null)
            {
                return Unauthorized(new { Message = "Geçersiz kod! Lütfen tekrar giriş yapın." });
            }

            var TargetUsername= UserController.Users.FirstOrDefault(u => u.Username == requestDto.TargetUsername);
            if (TargetUsername == null)
            {
                return NotFound(new { Message = "Kullanıcı bulunamadı!" });
            }

            var newMessage = new Messages
            {
                Id = AllMessages.Count + 1,
                SenderUsername = SenderUsername,      // Kod'dan bulduk
                TargetUsername = requestDto.TargetUsername,
                MessageContent = requestDto.MessageContent,
                SentAt = DateTime.Now,
                Code = requestDto.Code
            };

            AllMessages.Add(newMessage); //mesajı listeye ekledikl

            return Ok(new
            {
                Message = $"Mesaj {TargetUsername.Username} kişisine gönderildi",
                MessageId = newMessage.Id
            });
        }

        [HttpGet("GetMessages")]
        public IActionResult GetMessage([FromQuery] string username) //FromQuery url den parametre alır  | username hangi kullanıcının mesajlarını istiyoruuz
        {
            var userMessages=AllMessages //tüm mesajlardan göndericisi ya da alıcısı username olanı zamana göre liste formunda  getir
                .Where(m=>m.SenderUsername == username||m.TargetUsername == username)
                .OrderBy(m=>m.SentAt) //zamana göre sırala
                .ToList();

            if(userMessages==null || userMessages.Count == 0) //mesaj yoksa
            {
                return Ok(new List<Messages>());
            }

            return Ok(userMessages); //varsa mesajları return et
        }

        private string GetUserByCode(string code)
        {
            // Dictionaryde kodu ara
            var session = UserController.UserSessions
                .FirstOrDefault(x => x.Value == code);

            return session.Key;  // kullanıcı adını döndür
        }


    }
}
