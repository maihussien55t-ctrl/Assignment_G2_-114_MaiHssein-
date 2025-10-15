using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_G2__114_MaiHssein_.Q2
{
    internal class BasicAuthenticationService:IAuthenticationService
    {
        private string storedUsername = "Mai";
        private string storedPassword = "1234";
        private string storedRole = "Admin";

        public bool AuthenticateUser(string username, string password)
        {
            return username == storedUsername && password == storedPassword;
        }

        public bool AuthorizeUser(string username, string role)
        {
            return username == storedUsername && role == storedRole;
        }
    }
}
