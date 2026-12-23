using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace CuuLongTea.Models
{
    public class LoginInput
    {
        [Required(ErrorMessage = "Bạn nhập email nhé.")]
        [EmailAddress(ErrorMessage = "Email chưa đúng định dạng.")]
        [StringLength(254, ErrorMessage = "Email quá dài.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Bạn nhập mật khẩu nhé.")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "Mật khẩu cần từ 8 đến 128 ký tự.")]
        public string Password { get; set; }
    }

    public class RegisterInput : LoginInput
    {
        [Required(ErrorMessage = "Bạn nhập họ tên nhé.")]
        [StringLength(80, ErrorMessage = "Họ tên tối đa 80 ký tự.")]
        public string FullName { get; set; }

        [Compare("Password", ErrorMessage = "Hai mật khẩu chưa khớp.")]
        public string Confirmation { get; set; }
    }

    public static class Passwords
    {
        private const int Iterations = 600000;
        private static byte[] Derive(string password, byte[] salt)
        {
            using (var hash = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                return hash.GetBytes(32);
        }

        public static string Hash(string password)
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(Derive(password, salt));
        }

        public static bool Matches(string password, string stored)
        {
            var parts = stored.Split('.');
            var actual = Derive(password, Convert.FromBase64String(parts[0]));
            var expected = Convert.FromBase64String(parts[1]);
            if (expected.Length != actual.Length) return false;
            var difference = 0;
            for (int i = 0; i < actual.Length; i++) difference |= actual[i] ^ expected[i];
            return difference == 0;
        }
    }
}
