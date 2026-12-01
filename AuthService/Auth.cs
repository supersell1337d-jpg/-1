using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService
{
    internal class Auth
    {
        private static Auth main;
        private Auth()
        { }
        public static Auth Main
        {
            get
            {
                 if (main==null)
                    main=new Auth();
                return main;
            }

        }
        public AuthResult Login(string login,string password)
        {
            AuthChek rep = new AuthChek();
            if (rep.UserChek(login, password))
                return new AuthResult(true, "Успешно");
            return new AuthResult(false, "Ошибка");
        }
    }
}
