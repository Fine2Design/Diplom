using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using AutomatedVehicleDirectory.Data;
using AutomatedVehicleDirectory.Models;

namespace AutomatedVehicleDirectory.Services
{
    public class AuthService
    {
        private readonly ApplicationDbContext _context;
        private User? _currentUser;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public User? CurrentUser => _currentUser;
        public bool IsLoggedIn => _currentUser != null;
        public bool IsAdmin => _currentUser?.Role == UserRole.Admin;

        public async Task<bool> RegisterAsync(string username, string password, UserRole role = UserRole.User)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Ошибка: Имя пользователя и пароль не могут быть пустыми.");
                return false;
            }

            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                Console.WriteLine("Ошибка: Пользователь с таким именем уже существует.");
                return false;
            }

            var passwordHash = HashPassword(password);
            var user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                Role = role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            Console.WriteLine("Регистрация прошла успешно!");
            return true;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Ошибка: Введите имя пользователя и пароль.");
                return false;
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null || !VerifyPassword(password, user.PasswordHash))
            {
                Console.WriteLine("Ошибка: Неверное имя пользователя или пароль.");
                return false;
            }

            _currentUser = user;
            Console.WriteLine($"Добро пожаловать, {user.Username}! Роль: {GetRoleDisplayName(user.Role)}");
            return true;
        }

        public void Logout()
        {
            if (_currentUser != null)
            {
                Console.WriteLine($"До свидания, {_currentUser.Username}!");
                _currentUser = null;
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }

        private string GetRoleDisplayName(UserRole role)
        {
            return role switch
            {
                UserRole.Admin => "Администратор",
                UserRole.User => "Пользователь",
                _ => "Неизвестно"
            };
        }
    }
}
