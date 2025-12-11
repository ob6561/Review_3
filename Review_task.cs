using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Review_3
{
    public class EmailException : Exception
    {
        public EmailException(string message) : base(message) { }
    }
    public class Review_task
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public Review_task(int id, string name, string email)
        {
            ID = id;
            Name = name;
            if (!IsValidEmail(email))
            {
                throw new EmailException($"Invalid email format: {email}");
            }
            Email = email;
        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
        public static void Main(string[] args)
        {
            try
            {
                Review_task rt = new Review_task(1,"Om Bandyopadhyay","ob6561@srmist.edu.in");
                Console.WriteLine("Employee created ");
            }
            catch (EmailException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

    }

}
