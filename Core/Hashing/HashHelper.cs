using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Core.Hashing
{
    public static class HashHelper
    {
        public static string CreatePasswordHash(string password, out string passwordSalt)
        {
            using var hmac = new HMACSHA512();
            var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            passwordSalt = Convert.ToBase64String(hmac.Key);
            return Convert.ToBase64String(passwordHash);
        }
        public static bool VerifyPasswordHash(string password, string storedHash, string passwordSalt)
        {
            var key = Convert.FromBase64String(passwordSalt);

            using var hmac = new HMACSHA512(key);

            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            var computedHashString = Convert.ToBase64String(computedHash);

            return computedHashString == storedHash;
        }
    }
}
