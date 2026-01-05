using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Text;

namespace AfricanCultureAPI.Handler
{
    public static class PasswordHashHandler
    {
        private static readonly RandomNumberGenerator _randomNumberGenerator = RandomNumberGenerator.Create();
        private const int _iterationCount = 10000;

        public static string HashPassword(string password)
        {
            int saltSize = 128 / 8;
            var salt = new byte[saltSize];
            _randomNumberGenerator.GetBytes(salt);

            var subkey = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA512,
                iterationCount: _iterationCount,
                numBytesRequested: 256 / 8);

            var outputBytes = new byte[13 + salt.Length + subkey.Length];
            outputBytes[0] = 0x01; // Format marker

            WriteNetworkByteOrder(outputBytes, 1, (uint)KeyDerivationPrf.HMACSHA512);
            WriteNetworkByteOrder(outputBytes, 5, _iterationCount);
            WriteNetworkByteOrder(outputBytes, 9, (uint)saltSize);
            Buffer.BlockCopy(salt, 0, outputBytes, 13, salt.Length);
            Buffer.BlockCopy(subkey, 0, outputBytes, 13 + saltSize, subkey.Length);

            return Convert.ToBase64String(outputBytes);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                var hashedPasswordBytes = Convert.FromBase64String(hashedPassword);

                var prf = (KeyDerivationPrf)ReadNetworkByteOrder(hashedPasswordBytes, 1);
                var iterationCount = (int)ReadNetworkByteOrder(hashedPasswordBytes, 5);
                var saltLength = (int)ReadNetworkByteOrder(hashedPasswordBytes, 9);

                if (saltLength < 128 / 8)
                    return false;

                var salt = new byte[saltLength];
                Buffer.BlockCopy(hashedPasswordBytes, 13, salt, 0, salt.Length);

                var subkeyLength = hashedPasswordBytes.Length - 13 - saltLength;
                if (subkeyLength < 128 / 8)
                    return false;

                var expectedSubkey = new byte[subkeyLength];
                Buffer.BlockCopy(hashedPasswordBytes, 13 + saltLength, expectedSubkey, 0, expectedSubkey.Length);

                var actualSubkey = KeyDerivation.Pbkdf2(password, salt, prf, iterationCount, subkeyLength);

                return CryptographicOperations.FixedTimeEquals(actualSubkey, expectedSubkey);
            }
            catch
            {
                return false;
            }
        }

        private static void WriteNetworkByteOrder(byte[] buffer, int offset, uint value)
        {
            buffer[offset + 0] = (byte)(value >> 24);
            buffer[offset + 1] = (byte)(value >> 16);
            buffer[offset + 2] = (byte)(value >> 8);
            buffer[offset + 3] = (byte)(value >> 0);
        }

        private static uint ReadNetworkByteOrder(byte[] buffer, int offset)
        {
            return (uint)buffer[offset + 0] << 24
                 | (uint)buffer[offset + 1] << 16
                 | (uint)buffer[offset + 2] << 8
                 | buffer[offset + 3];
        }
    }
}
