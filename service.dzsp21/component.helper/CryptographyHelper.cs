using component.common.model;
using component.helper.Interface;

using System;
using System.Security.Cryptography;
using System.Text;

namespace component.helper
{
    public class CryptographyHelper : ICryptographyHelper
    {
        private readonly AppSettings _appSettings;
        public CryptographyHelper(AppSettings appSettings)
        {
            _appSettings = appSettings;
        }
        public string Encrypt(string data, string cryptoKey)
        {
            if (string.IsNullOrEmpty(cryptoKey))
                cryptoKey = _appSettings.CryptoKey;

            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            rijndaelCipher.Mode = CipherMode.CBC; //remember this parameter
            rijndaelCipher.Padding = PaddingMode.PKCS7; //remember this parameter

            rijndaelCipher.KeySize = 0x80;
            rijndaelCipher.BlockSize = 0x80;
            byte[] pwdBytes = Encoding.UTF8.GetBytes(cryptoKey);
            byte[] keyBytes = new byte[0x10];
            int len = pwdBytes.Length;

            if (len > keyBytes.Length)
            {
                len = keyBytes.Length;
            }

            Array.Copy(pwdBytes, keyBytes, len);
            rijndaelCipher.Key = keyBytes;
            rijndaelCipher.IV = keyBytes;
            ICryptoTransform transform = rijndaelCipher.CreateEncryptor();
            byte[] plainText = Encoding.UTF8.GetBytes(data);

            return Convert.ToBase64String
            (transform.TransformFinalBlock(plainText, 0, plainText.Length));
        }

        public string Decrypt(string data, string cryptoKey)
        {
            if (string.IsNullOrEmpty(cryptoKey))
                cryptoKey = _appSettings.CryptoKey;

            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            rijndaelCipher.Mode = CipherMode.CBC;
            rijndaelCipher.Padding = PaddingMode.PKCS7;

            rijndaelCipher.KeySize = 0x80;
            rijndaelCipher.BlockSize = 0x80;
            byte[] encryptedData = Convert.FromBase64String(data);
            byte[] pwdBytes = Encoding.UTF8.GetBytes(cryptoKey);
            byte[] keyBytes = new byte[0x10];
            int len = pwdBytes.Length;

            if (len > keyBytes.Length)
            {
                len = keyBytes.Length;
            }

            Array.Copy(pwdBytes, keyBytes, len);
            rijndaelCipher.Key = keyBytes;
            rijndaelCipher.IV = keyBytes;
            byte[] plainText = rijndaelCipher.CreateDecryptor().TransformFinalBlock
                        (encryptedData, 0, encryptedData.Length);

            return Encoding.UTF8.GetString(plainText);
        }
        //public string Encrypt(string value, string key)
        //{
        //    byte[] results;
        //    UTF8Encoding UTF8 = new UTF8Encoding();

        //    // Step 1. Hash the passphrase using MD5
        //    // Use the MD5 hash generator as the result is a 128-bit byte array
        //    // which is a valid length for the TripleDES encoder used below

        //    //MD5CryptoServiceProvider hashProvider = new MD5CryptoServiceProvider(); //not FIPS compliant
        //    //pad key to at least 16 characters
        //    if (key.Length < 16)
        //    {
        //        //append zeros
        //        key = key + new String('0', 16 - key.Length);
        //    }

        //    byte[] TDESKey = UTF8Encoding.UTF8.GetBytes(key); //hashProvider.ComputeHash(UTF8Encoding.UTF32.GetBytes(key)); //replaced code accdg to FIPS requirement

        //    // Step 2. Create a new TripleDESCryptoServiceProvider object
        //    TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();

        //    // Step 3. Setup the encoder
        //    TDESAlgorithm.Key = TDESKey;
        //    TDESAlgorithm.Mode = CipherMode.ECB;
        //    TDESAlgorithm.Padding = PaddingMode.PKCS7;

        //    // Step 4. Convert the input string to a byte[]
        //    byte[] dataToEncrypt = UTF8.GetBytes(value);

        //    // Step 5. Attempt to encrypt the string
        //    try
        //    {
        //        ICryptoTransform encryptor = TDESAlgorithm.CreateEncryptor();
        //        results = encryptor.TransformFinalBlock(dataToEncrypt, 0, dataToEncrypt.Length);
        //    }
        //    finally
        //    {
        //        // Clear the TripleDes and Hashprovider services of any sensitive information
        //        TDESAlgorithm.Clear();
        //        //hashProvider.Clear();
        //    }

        //    // Step 6. Return the encrypted string as a base64 encoded string
        //    return Convert.ToBase64String(results);
        //}
        //public string Decrypt(string value, string key)
        //{
        //    byte[] results;
        //    UTF8Encoding UTF8 = new UTF8Encoding();

        //    // Step 1. Hash the passphrase using MD5
        //    // Use the MD5 hash generator as the result is a 128-bit byte array
        //    // which is a valid length for the TripleDES encoder used below

        //    //MD5CryptoServiceProvider hashProvider = new MD5CryptoServiceProvider(); //not FIPS compliant
        //    //pad key to at least 16 characters if under
        //    if (key.Length < 16)
        //    {
        //        //append zeros
        //        key = key + new String('0', 16 - key.Length);
        //    }

        //    byte[] TDESKey = UTF8Encoding.UTF8.GetBytes(key); //hashProvider.ComputeHash(UTF8.GetBytes(key)); //replaced code accdg to FIPS requirement

        //    // Step 2. Create a new TripleDESCryptoServiceProvider object
        //    TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();

        //    // Step 3. Setup the decoder
        //    TDESAlgorithm.Key = TDESKey;
        //    TDESAlgorithm.Mode = CipherMode.ECB;
        //    TDESAlgorithm.Padding = PaddingMode.PKCS7;

        //    // Step 4. Convert the input string to a byte[]
        //    byte[] dataToDecrypt = Convert.FromBase64String(value.Replace(' ', '+')); //.Replace(' ', '+') necessary to resolve "Invalid length for a Base-64 char array

        //    // Step 5. Attempt to decrypt the string
        //    try
        //    {
        //        ICryptoTransform decryptor = TDESAlgorithm.CreateDecryptor();
        //        results = decryptor.TransformFinalBlock(dataToDecrypt, 0, dataToDecrypt.Length);
        //    }
        //    finally
        //    {
        //        // Clear the TripleDes and Hashprovider services of any sensitive information
        //        TDESAlgorithm.Clear();
        //        //hashProvider.Clear();
        //    }

        //    // Step 6. Return the decrypted string in UTF8 format
        //    return UTF8.GetString(results);
        //}
    }
}
