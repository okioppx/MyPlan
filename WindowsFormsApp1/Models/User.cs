using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Models
{
    public class Agent
    {
        public int UserId { get; set; }
        public string LoginOrEmail { get; set; }
        public string Password { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool RememberMe { get; set; }
    }
}

