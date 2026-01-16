using System.ComponentModel.DataAnnotations;

namespace SoaClient.Models
{
    // Dữ liệu gửi lên để Login
    public class LoginRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Password")]
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
    }

    // Dữ liệu nhận về từ API (Chứa Token)
    public class LoginResponse
    {
        public string Token { get; set; }
        public string Message { get; set; }
    }
}