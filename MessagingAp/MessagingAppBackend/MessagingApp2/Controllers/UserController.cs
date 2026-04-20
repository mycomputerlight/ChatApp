using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace MessagingApp2.Controllers
{
    [ApiController]
    [Route("User")]
    public class UserController : ControllerBase
    {
        public static List<User> Users = new List<User>(); //kullanıcıların tutulduğu (tüm bilgileriyle) Users listesi
        public static Dictionary<string, string> UserSessions = new Dictionary<string, string>(); //kullanıcı-kod verilerini tutan dict 


        [HttpPost("Register")]
        public IActionResult UserRegister([FromBody] UserRegister request)
        {
            if (request == null)
            {
                return BadRequest(new { Message = "Tüm bilgileri giriniz" });
            }

            if(string.IsNullOrWhiteSpace(request.Username)|| string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { Message = "Kullanıcı adı ya da şifre boş olamaz" });
            }

            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Surname))
            {
                return BadRequest(new { Message = "Ad ve soyad boş olamaz" });
            }


            User CurrentUser = new User()
            {
                Name = request.Name,
                Surname = request.Surname,
                Username = request.Username,
                Mail=request.Mail,
                Password= request.Password, 
            };
            var ExistingUsername=Users.FirstOrDefault(u=>u.Username==CurrentUser.Username);

            if (ExistingUsername == null)
            {
                Users.Add(CurrentUser);
                return Ok(new { Message = "Kayıt başarıyla oluşturuldu" });
            }
            else
            {
                return BadRequest(new { Message = "Bu kullanıcı adını alamazsınız." });
            }
            
        }

        private string GenerateCode()
        {
            var Random = new Random();
            var Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(Chars, 8).Select(s => s[Random.Next(s.Length)]).ToArray());
            //Chars ı 8 kere gez ve her birinde rastgele bir indis seç seçilen indisleri dizi de tut diziyi stringe çevir ve return et
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] Login request)
        {
            if (request == null) //ikisi de boşsa
            {
                return BadRequest(new { Message = "Kullanıcı adı ve şifre giriniz" });
            }

            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) //şifre ya da kullanıcı adı boş olmamalı
            {
                return BadRequest(new { Message = "Kullanıcı adı ya da şifre boş olamaz" });
            }


            var CurrentUser=Users.FirstOrDefault(u=>u.Username== request.Username&&u.Password==request.Password); //kullanıcıyı bul

            if(CurrentUser == null) //kullanıcı yoksa
            {
                return BadRequest(new {Message="Hatalı giriş!"});
            }

            string Code = GenerateCode(); //else durumunda yani kullanıcı bulunduysa kullanıcı için kod üret
            CurrentUser.Code = Code;

           
            UserSessions[CurrentUser.Username] = Code;  // Dictionarye kaydet

            //giriş başarılı ise
            // Kodu frontend'e gönder
            return Ok(new
            {
                Message = "Giriş başarılı",
                Code = Code,              // FRONTENDE GÖNDER
                Username = CurrentUser.Username
            });

        }


        [HttpGet("GetAllUsers")]
        public IActionResult GetAllUsers()
        {
            var allUsers = Users.Select(u => new { u.Username }).ToList();
            return Ok(allUsers);
        }


    }

        

}
