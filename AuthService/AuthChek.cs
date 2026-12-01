using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService
{
    internal class AuthChek
    {
        public bool UserChek(string login, string password)
        {
            if(login == "admin" && password == "12345")
            {
                return true;
            }
            return false;
        }
    }
}
