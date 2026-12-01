using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService
{
    internal class AuthResult
    {
        public bool Success;
        public string Message;
        public AuthResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}
