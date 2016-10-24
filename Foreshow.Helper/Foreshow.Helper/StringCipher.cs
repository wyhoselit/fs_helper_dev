// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StringCipher.cs" company="">
//   
// </copyright>
// <summary>
//   The string cipher.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Cryptography;
    using System.Text;

    using log4net;

    #endregion

    /// <summary>
    ///     The string cipher.
    /// </summary>
    public static class StringCipher
    {
        // http://stackoverflow.com/questions/10168240/encrypting-decrypting-a-string-in-c-sharp
        // This constant string is used as a "salt" value for the PasswordDeriveBytes function calls.
        // This size of the IV (in bytes) must = (keysize / 8).  Default keysize is 256, so the IV must be
        // 32 bytes long.  Using a 16 character string here gives us 32 bytes when converted to a byte array.
        // string encryptedstring = "plaintext".Encrypt(password);
        // string decryptedstring = "encryptedstring".Decrypt(password);    
        // This constant is used to determine the keysize of the encryption algorithm.
        /// <summary>
        ///     The keysize.
        /// </summary>
        private const int keysize = 256;

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The init vector bytes.
        /// </summary>
        private static readonly byte[] initVectorBytes = Encoding.ASCII.GetBytes("f9o7r4e1s7h8o4w9");


        public static string HashSha1(this string input)
        {
            //http://stackoverflow.com/questions/17292366/hashing-with-sha1-algorithm-in-c-sharp
            var hash = (new SHA1Managed()).ComputeHash(Encoding.UTF8.GetBytes(input));
            return string.Join("", hash.Select(b => b.ToString("X2")).ToArray());
        }

        public static string HashSha1Base64(this string input)
        {
            //https://github.com/creamdog/Nancy.LightningCache
            var hash = (new SHA1Managed()).ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(hash);
        }
        /// <summary>
        /// The encrypt.
        /// </summary>
        /// <param name="plainText">
        /// The plain text.
        /// </param>
        /// <param name="passPhrase">
        /// The pass phrase.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string Encrypt(this string plainText, string passPhrase = null)
        {
            try
            {
                var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
                if (passPhrase.IsNull())
                {
                    passPhrase = Environment.MachineName + "@FS";
                }

                using (var password = new PasswordDeriveBytes(passPhrase, null))
                {
                    var keyBytes = password.GetBytes(keysize / 8);
                    using (var symmetricKey = new RijndaelManaged())
                    {
                        symmetricKey.Mode = CipherMode.CBC;
                        using (var encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes))
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                using (
                                    var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write)
                                    )
                                {
                                    cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                                    cryptoStream.FlushFinalBlock();
                                    var cipherTextBytes = memoryStream.ToArray();
                                    return Convert.ToBase64String(cipherTextBytes);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// The decrypt.
        /// </summary>
        /// <param name="cipherText">
        /// The cipher text.
        /// </param>
        /// <param name="passPhrase">
        /// The pass phrase.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string Decrypt(this string cipherText, string passPhrase = null)
        {
            try
            {
                var cipherTextBytes = Convert.FromBase64String(cipherText);
                if (passPhrase.IsNull())
                {
                    passPhrase = Environment.MachineName + "@FS";
                }

                using (var password = new PasswordDeriveBytes(passPhrase, null))
                {
                    var keyBytes = password.GetBytes(keysize / 8);
                    using (var symmetricKey = new RijndaelManaged())
                    {
                        symmetricKey.Mode = CipherMode.CBC;
                        using (var decryptor = symmetricKey.CreateDecryptor(keyBytes, initVectorBytes))
                        {
                            using (var memoryStream = new MemoryStream(cipherTextBytes))
                            {
                                using (
                                    var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                                {
                                    var plainTextBytes = new byte[cipherTextBytes.Length];
                                    var decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                                    return Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}