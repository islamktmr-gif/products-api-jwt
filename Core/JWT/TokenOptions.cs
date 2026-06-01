using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.JWT
{
    public class TokenOptions
    {
        public string SecretKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int Expiration { get; set; }
    }

    public class AccessToken 
    {
        public string Token { get; set; }
        public int Expiration { get; set; }
    }
}
