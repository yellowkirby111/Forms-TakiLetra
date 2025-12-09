using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Forms_TakiLetra.Models
{
    public class UserData
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public bool IsAdmin => Role == "Admin";

        private static readonly string FilePath = Path.Combine(Application.StartupPath, "Users.txt");

        public static List<UserData> LoadUsers()
        {
            if (!File.Exists(FilePath))
            {
                return new List<UserData>();
            }

            var users = new List<UserData>();
            var lines = File.ReadAllLines(FilePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(':');
                if (parts.Length == 3)
                {
                    users.Add(new UserData
                    {
                        Username = parts[0],
                        Password = parts[1],
                        Role = parts[2]
                    });
                }
            }
            return users;
        }

        public static void SaveUsers(List<UserData> users)
        {
            var lines = users.Select(u => $"{u.Username}:{u.Password}:{u.Role}");
            File.WriteAllLines(FilePath, lines);
        }
    }
}