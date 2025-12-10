using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BanHang
{
    class QLBQAO__Encrypted
    {
        // ================================================================
        // 1. MÃ HÓA ĐỐI XỨNG - AES (DÙNG CHO NHÀ CUNG CẤP)
        // ================================================================
        private const string AES_KEY = "b14ca5898a4e4133bbce2ea2315a1916"; 
        private const string AES_IV = "8081828384858687";                 

        public static string EncryptAES(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return plainText;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(AES_KEY);
                aes.IV = Encoding.UTF8.GetBytes(AES_IV);

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                return Convert.ToBase64String(encryptedBytes);
            }
        }

        public static string DecryptAES(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText)) return cipherText;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(AES_KEY);
                aes.IV = Encoding.UTF8.GetBytes(AES_IV);

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                byte[] decryptedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }

        // ================================================================
        // 2. MÃ HÓA BẤT ĐỐI XỨNG - RSA (DÙNG CHO KHÁCH HÀNG)
        // ================================================================
        public static void GenerateRSAKeys()
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(2048))
            {
                string publicKey = rsa.ToXmlString(false);
                string privateKey = rsa.ToXmlString(true);

                Directory.CreateDirectory("Keys");
                File.WriteAllText("Keys/public_key.xml", publicKey);
                File.WriteAllText("Keys/private_key.xml", privateKey);
            }
        }

        public static string EncryptRSA(string plainText, string publicKeyXml)
        {
            if (string.IsNullOrEmpty(plainText)) return plainText;

            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicKeyXml);
                byte[] dataBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encrypted = rsa.Encrypt(dataBytes, true); // OAEP padding
                return Convert.ToBase64String(encrypted);
            }
        }

        public static string DecryptRSA(string cipherText, string privateKeyXml)
        {
            if (string.IsNullOrEmpty(cipherText)) return cipherText;

            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKeyXml);
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                byte[] decrypted = rsa.Decrypt(cipherBytes, true);
                return Encoding.UTF8.GetString(decrypted);
            }
        }

        // ================================================================
        // 3. MÃ HÓA LAI - HYBRID (AES + RSA) → DÙNG CHO MẶT HÀNG
        // ================================================================
        public static (byte[] encryptedData, byte[] encryptedKey, byte[] iv) EncryptHybrid(string plainText, string rsaPublicKey)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Dữ liệu không được rỗng.");

            using (Aes aes = Aes.Create())
            {
                aes.GenerateKey();  // Tạo khóa AES ngẫu nhiên
                aes.GenerateIV();   // Tạo IV ngẫu nhiên

                // Mã hóa dữ liệu bằng AES
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedData = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                // Mã hóa khóa AES bằng RSA
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(rsaPublicKey);
                    byte[] encryptedKey = rsa.Encrypt(aes.Key, true); // OAEP
                    return (encryptedData, encryptedKey, aes.IV);
                }
            }
        }

        public static string DecryptHybrid(byte[] encryptedData, byte[] encryptedKey, byte[] iv, string rsaPrivateKey)
        {
            if (encryptedData == null || encryptedKey == null || iv == null)
                throw new ArgumentNullException("Dữ liệu mã hóa không hợp lệ.");

            // Giải mã khóa AES bằng RSA
            byte[] aesKey;
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(rsaPrivateKey);
                aesKey = rsa.Decrypt(encryptedKey, true);
            }

            // Giải mã dữ liệu bằng AES
            using (Aes aes = Aes.Create())
            {
                aes.Key = aesKey;
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedData, 0, encryptedData.Length);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }
}

