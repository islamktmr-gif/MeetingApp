using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeetingApp.Models
{
    public static class Repository
    {
        private static List<Userinfo> _users = new List<Userinfo>();

        static Repository()
        {
            _users.Add(new Userinfo() { Id = 1, Name = "Ali", Email = "ali@gmail.com", Phone = "1234567890", WillAttend = true });
            _users.Add(new Userinfo() { Id = 2, Name = "Ayşe", Email = "ayşe@gmail.com", Phone = "0987654321", WillAttend = true });
            _users.Add(new Userinfo() { Id = 3, Name = "Mehmet", Email = "mehmet@gmail.com", Phone = "1111111111", WillAttend = true });
        }
        public static List<Userinfo> Users
        {
            get { return _users; }
        }

        public static void AddUser(Userinfo user)
        {
            user.Id = _users.Count + 1;
            _users.Add(user);
        }

        public static Userinfo? GetUserById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }
    }
}