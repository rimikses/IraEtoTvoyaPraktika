using FurnitureStoreApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace FurnitureStoreApp.Services
{
    public class AuthService
    {
        private static AuthService _instance;
        private readonly string _usersFilePath = @"Data\users.json";
        private List<User> _users;

        public static AuthService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AuthService();
                }
                return _instance;
            }
        }

        public User CurrentUser { get; private set; }

        private AuthService()
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (File.Exists(_usersFilePath))
            {
                var json = File.ReadAllText(_usersFilePath);
                _users = JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
            }
            else
            {
                _users = new List<User>();
                CreateDefaultAdmin();
            }
        }

        private void CreateDefaultAdmin()
        {
            var admin = new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = HashPassword("admin123"),
                Email = "admin@furniture.com",
                Role = UserRole.Admin,
                RegistrationDate = DateTime.Now
            };
            _users.Add(admin);
            SaveUsers();
        }

        private void SaveUsers()
        {
            var json = JsonConvert.SerializeObject(_users, Formatting.Indented);
            Directory.CreateDirectory(Path.GetDirectoryName(_usersFilePath));
            File.WriteAllText(_usersFilePath, json);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        public bool Register(string username, string password, string email)
        {
            if (_users.Any(u => u.Username == username))
                return false;

            var newUser = new User
            {
                Id = _users.Count + 1,
                Username = username,
                PasswordHash = HashPassword(password),
                Email = email,
                Role = UserRole.Customer,
                RegistrationDate = DateTime.Now
            };

            _users.Add(newUser);
            SaveUsers();
            return true;
        }

        public bool Login(string username, string password)
        {
            var user = _users.FirstOrDefault(u =>
                u.Username == username &&
                u.PasswordHash == HashPassword(password));

            if (user != null)
            {
                CurrentUser = user;
                return true;
            }

            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.Role == UserRole.Admin;
        }
    }
}