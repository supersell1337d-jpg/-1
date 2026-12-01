using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService
{
    public class User
    {
        public string login;
        public string name;

        public User(string login,string name)
        {
            this.login = login;
            this.name= name;
        }
    }
}
