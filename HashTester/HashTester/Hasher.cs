/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Core of the program, handles all the hashing
 *@file: hasher.cs
 *@note: Can be used as a standalone support script
 */

using Force.Crc32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HashTester
{
    public class Hasher
    {
        private const uint sizeOfBufferOfBlocks = 8192; //8KB buffer for reading file in blocks for checksum calculation, can be adjusted for performance

        /// <summary>
        /// Max length of pepper that CheckPepper is willing to brute force (256^n candidates)
        /// </summary>
        public const int MaxPepperLengthToCheck = 3;

        /// <summary>
        /// True if the last IsUsingSaltAndPepper call ended because the user cancelled the Salt and Pepper dialog
        /// </summary>
        public bool LastSaltPepperDialogCancelled { get; private set; }
        public enum HashingAlgorithm
        {
            MD5,
            SHA1,
            SHA256,
            SHA512,
            RIPEMD160,
            CRC32
        }

        #region Gradual Hashing
        /// <summary>
        /// Returns Arrray of Strings that are gradually hashed with the desired algorithm
        /// </summary>
        /// <param name="text"></param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public string[] GradualHashing(string text, HashingAlgorithm algorithm)
        {
            string[] gradualHashing = new string[text.Length];
            string textCurrentlyHashing = "";
            for (int i = 0; i < text.Length; i++)
            {
                textCurrentlyHashing += text[i].ToString();
                gradualHashing[i] = Hash(textCurrentlyHashing, algorithm);
            }
            return gradualHashing;
        }
        /// <summary>
        /// Returns Arrray of Strings that are gradually hashed with the desired algorithm and Pepper
        /// </summary>
        /// <param name="text"></param>
        /// <param name="useSalt">Returns randomly generated salt</param>
        /// <param name="usePepper">Returns randomly generated pepper</param>
        /// <param name="salt"></param>
        /// <param name="pepper"></param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public string[] GradualHashingSaltPepper(string text, bool useSalt, bool usePepper, string salt, string pepper, HashingAlgorithm algorithm)
        {
            string[] gradualHashing = new string[text.Length];
            string textCurrentlyHashing = "";
            //SaltPepper Logic
            if (useSalt)
            {
                if (String.IsNullOrEmpty(salt)) text = salt + text;
                else MessageBox.Show(Languages.Translate(Languages.L.SaltNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (usePepper)
            {
                if (String.IsNullOrEmpty(pepper)) text += pepper;
                else MessageBox.Show(Languages.Translate(Languages.L.PepperNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //Hashing
            for (int i = 0; i < text.Length; i++)
            {
                textCurrentlyHashing += text[i].ToString();
                gradualHashing[i] = Hash(textCurrentlyHashing, algorithm);
            }
            return gradualHashing;
        }

        #endregion

        #region Main Hashing

        /// <summary>
        /// Takes a string and an algorithm and creates a hash
        /// </summary>
        /// <param name="text"></param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public string Hash(string text, HashingAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5(text);
                case HashingAlgorithm.SHA1: return HashSHA1(text);
                case HashingAlgorithm.SHA256: return HashSHA256(text);
                case HashingAlgorithm.SHA512: return HashSHA512(text);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160(text);
                case HashingAlgorithm.CRC32: return HashCRC32(text);
                default: return null;
            }
        }


        /// <summary>
        /// Takes array of bytes and an algorithm and returns string
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public string Hash(byte[] bytes, HashingAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5(bytes);
                case HashingAlgorithm.SHA1: return HashSHA1(bytes);
                case HashingAlgorithm.SHA256: return HashSHA256(bytes);
                case HashingAlgorithm.SHA512: return HashSHA512(bytes);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160(bytes);
                case HashingAlgorithm.CRC32: return HashCRC32(bytes);
                default: return null;
            }
        }


        /// <summary>
        /// Takes a string and an algorithm and creates a hash  thats returned in byte array
        /// </summary>
        /// <param name="text"></param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public byte[] HashBytes(string text, HashingAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5Bytes(text);
                case HashingAlgorithm.SHA1: return HashSHA1Bytes(text);
                case HashingAlgorithm.SHA256: return HashSHA256Bytes(text);
                case HashingAlgorithm.SHA512: return HashSHA512Bytes(text);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160Bytes(text);
                case HashingAlgorithm.CRC32: return HashCRC32Bytes(text);
                default: return null;
            }
        }


        /// <summary>
        /// Takes an array and an algorithm and creates a hash that returned in byte array
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public byte[] HashBytes(byte[] bytes, HashingAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5Bytes(bytes);
                case HashingAlgorithm.SHA1: return HashSHA1Bytes(bytes);
                case HashingAlgorithm.SHA256: return HashSHA256Bytes(bytes);
                case HashingAlgorithm.SHA512: return HashSHA512Bytes(bytes);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160Bytes(bytes);
                case HashingAlgorithm.CRC32: return HashCRC32Bytes(bytes);
                default: return null;
            }
        }

        /// <summary>
        /// Creates a hash based algorithm with salt and pepper
        /// </summary>
        /// <param name="text"></param>
        /// <param name="useSalt"></param>
        /// <param name="usePepper"></param>
        /// <param name="salt"></param>
        /// <param name="pepper"></param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public string HashSaltPepper(string text, bool useSalt, bool usePepper, string salt, string pepper, HashingAlgorithm algorithm)
        {
            if (useSalt)
            {
                if (!String.IsNullOrEmpty(salt)) text = salt + text;
                else MessageBox.Show(Languages.Translate(Languages.L.SaltNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (usePepper)
            {
                if (!String.IsNullOrEmpty(pepper)) text += pepper;
                else MessageBox.Show(Languages.Translate(Languages.L.PepperNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5(text);
                case HashingAlgorithm.SHA1: return HashSHA1(text);
                case HashingAlgorithm.SHA256: return HashSHA256(text);
                case HashingAlgorithm.SHA512: return HashSHA512(text);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160(text);
                case HashingAlgorithm.CRC32: return HashCRC32(text);
                default: return "error";
            }
        }

        /// <summary>
        /// Takes an array of bytes, adds salt and or pepper and returns hash in string
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="useSalt">If add salt</param>
        /// <param name="usePepper">If add pepper</param>
        /// <param name="salt">Is ignored if useSalt is false</param>
        /// <param name="pepper">Is ignored if usePepper is false</param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public string HashSaltPepper(byte[] bytes, bool useSalt, bool usePepper, string salt, string pepper, HashingAlgorithm algorithm)
        {
            if (useSalt)
            {
                if (!String.IsNullOrEmpty(salt)) bytes = CombineArrays(Encoding.UTF8.GetBytes(salt), bytes);
                else MessageBox.Show(Languages.Translate(Languages.L.SaltNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (usePepper)
            {
                if (!String.IsNullOrEmpty(pepper)) bytes = CombineArrays(bytes, Encoding.UTF8.GetBytes(pepper));
                else MessageBox.Show(Languages.Translate(Languages.L.PepperNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5(bytes);
                case HashingAlgorithm.SHA1: return HashSHA1(bytes);
                case HashingAlgorithm.SHA256: return HashSHA256(bytes);
                case HashingAlgorithm.SHA512: return HashSHA512(bytes);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160(bytes);
                case HashingAlgorithm.CRC32: return HashCRC32(bytes);
                default: return "error";
            }
        }


        /// <summary>
        /// Takes an array of bytes, adds salt (in byte of arrays) and or pepper (in byte of arrays) and returns hash in string
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="useSalt">If add salt</param>
        /// <param name="usePepper">If add pepper</param>
        /// <param name="salt">Is ignored if useSalt is false</param>
        /// <param name="pepper">Is ignored if usePepper is false</param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public string HashSaltPepper(byte[] bytes, bool useSalt, bool usePepper, byte[] salt, byte[] pepper, HashingAlgorithm algorithm)
        {
            if (useSalt)
            {
                if (salt != null) bytes = CombineArrays(salt, bytes);
                else MessageBox.Show(Languages.Translate(Languages.L.SaltNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (usePepper)
            {
                if (pepper != null) bytes = CombineArrays(bytes, pepper);
                else MessageBox.Show(Languages.Translate(Languages.L.PepperNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5(bytes);
                case HashingAlgorithm.SHA1: return HashSHA1(bytes);
                case HashingAlgorithm.SHA256: return HashSHA256(bytes);
                case HashingAlgorithm.SHA512: return HashSHA512(bytes);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160(bytes);
                case HashingAlgorithm.CRC32: return HashCRC32(bytes);
                default: return "error";
            }
        }

        /// <summary>
        /// Takes a string, adds salt and or pepper and returns hash in array of bytes
        /// </summary>
        /// <param name="text"></param>
        /// <param name="useSalt">If add salt</param>
        /// <param name="usePepper">If add pepper</param>
        /// <param name="salt">Is ignored if useSalt is false</param>
        /// <param name="pepper">Is ignored if usePepper is false</param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public byte[] HashSaltPepperBytes(string text, bool useSalt, bool usePepper, string salt, string pepper, HashingAlgorithm algorithm)
        {
            if (useSalt)
            {
                if (!String.IsNullOrEmpty(salt)) text = salt + text;
                else MessageBox.Show(Languages.Translate(Languages.L.SaltNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (usePepper)
            {
                if (!String.IsNullOrEmpty(pepper)) text += pepper;
                else MessageBox.Show(Languages.Translate(Languages.L.PepperNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5Bytes(text);
                case HashingAlgorithm.SHA1: return HashSHA1Bytes(text);
                case HashingAlgorithm.SHA256: return HashSHA256Bytes(text);
                case HashingAlgorithm.SHA512: return HashSHA512Bytes(text);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160Bytes(text);
                case HashingAlgorithm.CRC32: return HashCRC32Bytes(text);
                default: return null;
            }
        }


        /// <summary>
        /// Takes an array of bytes, adds salt and or pepper and returns hash in array of bytes
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="useSalt">If add salt</param>
        /// <param name="usePepper">If add pepper</param>
        /// <param name="salt">Is ignored if useSalt is false</param>
        /// <param name="pepper">Is ignored if usePepper is false</param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public byte[] HashSaltPepperBytes(byte[] bytes, bool useSalt, bool usePepper, string salt, string pepper, HashingAlgorithm algorithm)
        {
            if (useSalt)
            {
                if (!String.IsNullOrEmpty(salt)) bytes = CombineArrays(Encoding.UTF8.GetBytes(salt), bytes);
                else MessageBox.Show(Languages.Translate(Languages.L.SaltNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (usePepper)
            {
                if (!String.IsNullOrEmpty(pepper)) bytes = CombineArrays(bytes, Encoding.UTF8.GetBytes(pepper));
                else MessageBox.Show(Languages.Translate(Languages.L.PepperNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5Bytes(bytes);
                case HashingAlgorithm.SHA1: return HashSHA1Bytes(bytes);
                case HashingAlgorithm.SHA256: return HashSHA256Bytes(bytes);
                case HashingAlgorithm.SHA512: return HashSHA512Bytes(bytes);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160Bytes(bytes);
                case HashingAlgorithm.CRC32: return HashCRC32Bytes(bytes);
                default: return null;
            }
        }


        /// <summary>
        /// Takes an array of bytes, adds salt (in byte of arrays) and or pepper (in byte of arrays) and returns hash in array of bytes
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="useSalt">If add salt</param>
        /// <param name="usePepper">If add pepper</param>
        /// <param name="salt">Is ignored if useSalt is false</param>
        /// <param name="pepper">Is ignored if usePepper is false</param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public byte[] HashSaltPepperBytes(byte[] bytes, bool useSalt, bool usePepper, byte[] salt, byte[] pepper, HashingAlgorithm algorithm)
        {
            if (useSalt)
            {
                if (salt != null) bytes = CombineArrays(salt, bytes);
                else MessageBox.Show(Languages.Translate(Languages.L.SaltNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (usePepper)
            {
                if (pepper != null) bytes = CombineArrays(bytes, pepper);
                else MessageBox.Show(Languages.Translate(Languages.L.PepperNotInicialized), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            switch (algorithm)
            {
                case HashingAlgorithm.MD5: return HashMD5Bytes(bytes);
                case HashingAlgorithm.SHA1: return HashSHA1Bytes(bytes);
                case HashingAlgorithm.SHA256: return HashSHA256Bytes(bytes);
                case HashingAlgorithm.SHA512: return HashSHA512Bytes(bytes);
                case HashingAlgorithm.RIPEMD160: return HashRIPEMD160Bytes(bytes);
                case HashingAlgorithm.CRC32: return HashCRC32Bytes(bytes);
                default: return null;
            }
        }

        /// <summary>
        /// Combines two arrays into one
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static T[] CombineArrays<T>(T[] first, T[] second)
        {
            T[] result = new T[first.Length + second.Length];
            Array.Copy(first, result, first.Length);
            Array.Copy(second, 0, result, first.Length, second.Length);
            return result;
        }

        #endregion

        #region Algorithms        

        #region MD5

        /// <summary>
        /// Hashes text to MD5
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in text form</returns>
        string HashMD5(string text)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant(); //returns as AA-BB-CC we need aabbcc
            }
        }

        /// <summary>
        /// Hashes bytes to MD5
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in text form</returns>
        string HashMD5(byte[] bytes)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant(); //returns as AA-BB-CC we need aabbcc
            }
        }

        /// <summary>
        /// Hashes bytes to MD5
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashMD5Bytes(byte[] bytes)
        {
            using (MD5 md5 = MD5.Create())
            {
                return md5.ComputeHash(bytes);
            }
        }

        /// <summary>
        /// Hashes text to MD5
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashMD5Bytes(string text)
        {
            using (MD5 md5 = MD5.Create())
            {
                return md5.ComputeHash(Encoding.UTF8.GetBytes(text));
            }
        }
        #endregion

        #region SHA1

        /// <summary>
        /// Hashes text to SHA1
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in text form</returns>
        string HashSHA1(string text)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] hashBytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Hashes bytes to SHA1
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in text form</returns>
        string HashSHA1(byte[] bytes)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] hashBytes = sha1.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Hashes bytes to SHA1
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashSHA1Bytes(byte[] bytes)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                return sha1.ComputeHash(bytes);
            }
        }

        /// <summary>
        /// Hashes text to SHA1
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashSHA1Bytes(string text)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                return sha1.ComputeHash(Encoding.UTF8.GetBytes(text));
            }
        }

        #endregion

        #region SHA-256

        /// <summary>
        /// Hashes text to SHA256
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in text form</returns>
        string HashSHA256(string text)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Hashes bytes to SHA256
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in text form</returns>
        string HashSHA256(byte[] bytes)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Hashes bytes to SHA256
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in byte form</returns>
        byte[] HashSHA256Bytes(byte[] bytes)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(bytes);
            }
        }

        /// <summary>
        /// Hashes text to SHA256
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashSHA256Bytes(string text)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
            }
        }
        #endregion

        #region SHA-512

        /// <summary>
        /// Hashes text to SHA512
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in text form</returns>
        string HashSHA512(string text)
        {
            using (SHA512 sha512 = SHA512.Create())
            {
                byte[] hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Hashes bytes to SHA512
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in text form</returns>
        string HashSHA512(byte[] bytes)
        {
            using (SHA512 sha512 = SHA512.Create())
            {
                byte[] hashBytes = sha512.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Hashes bytes to SHA512
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashSHA512Bytes(byte[] bytes)
        {
            using (SHA512 sha512 = SHA512.Create())
            {
                return sha512.ComputeHash(bytes);
            }
        }

        /// <summary>
        /// Hashes text to SHA512
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashSHA512Bytes(string text)
        {
            using (SHA512 sha512 = SHA512.Create())
            {
                return sha512.ComputeHash(Encoding.UTF8.GetBytes(text));
            }
        }
        #endregion

        #region RIPEMD-160

        /// <summary>
        /// Hashes text to RipeMD160
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in text form</returns>
        string HashRIPEMD160(string text)
        {
            using (RIPEMD160 ripemd160 = RIPEMD160.Create())
            {
                byte[] hashBytes = ripemd160.ComputeHash(Encoding.UTF8.GetBytes(text));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Hashes bytes to RipeMD160
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in text form</returns>
        string HashRIPEMD160(byte[] bytes)
        {
            using (RIPEMD160 ripemd160 = RIPEMD160.Create())
            {
                byte[] hashBytes = ripemd160.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Hashes bytes to RipeMD160
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashRIPEMD160Bytes(byte[] bytes)
        {
            using (RIPEMD160 ripemd160 = RIPEMD160.Create())
            {
                return ripemd160.ComputeHash(bytes);
            }
        }

        /// <summary>
        /// Hashes text to RipeMD160
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashRIPEMD160Bytes(string text)
        {
            using (RIPEMD160 ripemd160 = RIPEMD160.Create())
            {
                return ripemd160.ComputeHash(Encoding.UTF8.GetBytes(text));
            }
        }
        #endregion

        #region CRC32

        /// <summary>
        /// Hashes text to CRC32
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in text form</returns>
        /// <returns></returns>
        string HashCRC32(string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            uint crc = Crc32Algorithm.Compute(data);
            return crc.ToString("x8");
            /*OLD IMPLEMENTATION
             if (crc32Table == null) // Check if the table is initialized
            {
                CRC32Table();
            }
            //Main algorithm
            uint crcValue = 0xffffffff;
            byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(text);

            foreach (byte b in inputBytes)
            {
                byte tableIndex = (byte)((crcValue & 0xff) ^ b); //0xff ==> Hexadecimal number
                crcValue = (crcValue >> 8) ^ crc32Table[tableIndex]; //>> ==> bit shift - each byte of input data goes through CRC table
            }

            crcValue = ~crcValue; //~ ==> bit NOT
            return crcValue.ToString("x8"); //converts to a hexadecimal number using lowercase letters
            */
        }

        /// <summary>
        /// Hashes bytes to CRC32
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Hash in text form</returns>
        string HashCRC32(byte[] data)
        {
            uint crc = Crc32Algorithm.Compute(data);
            return crc.ToString("x8"); //converts to a hexadecimal number using lowercase letters
        }

        /// <summary>
        /// Hashes text to CRC32
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Hash in bytes form</returns>
        byte[] HashCRC32Bytes(string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            uint crc = Crc32Algorithm.Compute(data);
            return CrcToBigEndianBytes(crc);
        }

        /// <summary>
        /// Hashes bytes to CRC32
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Hash in text form</returns>
        byte[] HashCRC32Bytes(byte[] data)
        {
            uint crc = Crc32Algorithm.Compute(data);
            return CrcToBigEndianBytes(crc);
        }

        #endregion
        
        /// <summary>
        /// Converts CRC32 to bytes in the same (big-endian) order as its hex text form
        /// </summary>
        static byte[] CrcToBigEndianBytes(uint crc)
        {
            return new byte[] { (byte)(crc >> 24), (byte)(crc >> 16), (byte)(crc >> 8), (byte)crc };
        }

        /// <summary>
        /// Generates random salt based on lenght
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public string GenerateSalt(int length)
        {
            if (length <= 0) return string.Empty;
            byte[] salt = new byte[length];  //1 byte is converted to 2 hexadecimal char
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) { rng.GetBytes(salt); }
            return (BitConverter.ToString(salt).Replace("-", "").ToLowerInvariant()).Substring(0, length); //Returns only half of the string
        }

        /// <summary>
        /// Generates random pepper based on lenght
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public string GeneratePepper(int length)
        {
            if (length <= 0) return string.Empty;
            byte[] salt = new byte[length]; //1 byte is converted to 2 hexadecimal char
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) { rng.GetBytes(salt); }
            return (BitConverter.ToString(salt).Replace("-", "").ToLowerInvariant()).Substring(0, length); //Returns only half of the string
        }
        #endregion

        #region Checksum

        /// <summary>
        /// Creates a checksum from a filepath
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="algorithm"></param>
        /// <returns></returns>
        public static string FileChecksum(string filename, HashingAlgorithm algorithm)
        {
            try
            {
                switch (algorithm)
                {
                    case HashingAlgorithm.MD5:
                        {
                            using (MD5 md5 = MD5.Create())
                            using (FileStream stream = File.OpenRead(filename))
                            {
                                byte[] hash = md5.ComputeHash(stream);
                                return BitConverter.ToString(hash).Replace("-", "").ToLower();
                            }
                        }
                    case HashingAlgorithm.SHA1:
                        {
                            {
                                using (SHA1 sha1 = SHA1.Create())
                                using (FileStream stream = File.OpenRead(filename))
                                {
                                    byte[] hash = sha1.ComputeHash(stream);
                                    return BitConverter.ToString(hash).Replace("-", "").ToLower();
                                }
                            }
                        }
                    case HashingAlgorithm.SHA256:
                        {
                            {
                                using (SHA256 sha256 = SHA256.Create())
                                using (FileStream stream = File.OpenRead(filename))
                                {
                                    byte[] hash = sha256.ComputeHash(stream);
                                    return BitConverter.ToString(hash).Replace("-", "").ToLower();
                                }
                            }
                        }
                    case HashingAlgorithm.SHA512:
                        {
                            {
                                using (SHA512 sha512 = SHA512.Create())
                                using (FileStream stream = File.OpenRead(filename))
                                {
                                    byte[] hash = sha512.ComputeHash(stream);
                                    return BitConverter.ToString(hash).Replace("-", "").ToLower();
                                }
                            }
                        }
                    case HashingAlgorithm.RIPEMD160:
                        {
                            {
                                using (RIPEMD160 ripemd160 = RIPEMD160.Create())
                                using (FileStream stream = File.OpenRead(filename))
                                {
                                    byte[] hash = ripemd160.ComputeHash(stream);
                                    return BitConverter.ToString(hash).Replace("-", "").ToLower();
                                }
                            }
                        }
                    case HashingAlgorithm.CRC32:
                        using (FileStream stream = File.OpenRead(filename))
                        {
                            uint crc = 0xFFFFFFFF;
                            int currentByte;
                            while ((currentByte = stream.ReadByte()) != -1)
                            {
                                crc ^= (uint)currentByte;
                                for (int i = 0; i < 8; i++)
                                    crc = (crc >> 1) ^ (0xEDB88320 & (uint)-(crc & 1));
                            }
                            crc = ~crc;
                            return crc.ToString("x8"); //lowercase Hex string
                        }
                    default: return "error";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("File Checksum inside hasher.cs has threw error. " + ex.Message);
                return "error";
            }
        }

        /// <summary>
        /// Creates a checksum hash from a filepath with a cancellation token
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="algorithm"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public static string FileChecksum(string filename, HashingAlgorithm algorithm, CancellationToken token)
        {
            try
            {
                switch (algorithm)
                {
                    case HashingAlgorithm.MD5:
                        {
                            using (MD5 md5 = MD5.Create())
                            using (FileStream stream = File.OpenRead(filename))
                            {
                                //Using TransformBlock instead of ComputeHash to allow cancellation, since we can check for cancel request between blocks
                                byte[] buffer = new byte[sizeOfBufferOfBlocks];
                                int bytesRead;

                                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0) //read file in blocks
                                {
                                    token.ThrowIfCancellationRequested();
                                    md5.TransformBlock(buffer, 0, bytesRead, null, 0);
                                }
                                md5.TransformFinalBlock(Array.Empty<byte>(), 0, 0);

                                byte[] hash = md5.Hash;
                                return BitConverter.ToString(hash).Replace("-", "").ToLower();
                            }
                        }
                    case HashingAlgorithm.SHA1:
                        {
                            using (SHA1 sha1 = SHA1.Create())
                            using (FileStream stream = File.OpenRead(filename))
                            {
                                //Using TransformBlock instead of ComputeHash to allow cancellation, since we can check for cancel request between blocks
                                byte[] buffer = new byte[sizeOfBufferOfBlocks];
                                int bytesRead;

                                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0) //read file in blocks
                                {
                                    token.ThrowIfCancellationRequested();
                                    sha1.TransformBlock(buffer, 0, bytesRead, null, 0);
                                }
                                sha1.TransformFinalBlock(Array.Empty<byte>(), 0, 0);

                                byte[] hash = sha1.Hash;
                                return BitConverter.ToString(hash).Replace("-", "").ToLower();
                            }
                        }
                    case HashingAlgorithm.SHA256:
                        {
                            using (SHA256 sha256 = SHA256.Create())
                            using (FileStream stream = File.OpenRead(filename))
                            {
                                //Using TransformBlock instead of ComputeHash to allow cancellation, since we can check for cancel request between blocks
                                byte[] buffer = new byte[sizeOfBufferOfBlocks];
                                int bytesRead;

                                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0) //read file in blocks
                                {
                                    token.ThrowIfCancellationRequested();
                                    sha256.TransformBlock(buffer, 0, bytesRead, null, 0);
                                }
                                sha256.TransformFinalBlock(Array.Empty<byte>(), 0, 0);

                                byte[] hash = sha256.Hash;
                                return BitConverter.ToString(hash).Replace("-", "").ToLower();
                            }
                        }
                    case HashingAlgorithm.SHA512:
                        {
                            using (SHA512 sha512 = SHA512.Create())
                            using (FileStream stream = File.OpenRead(filename))
                            {
                                //Using TransformBlock instead of ComputeHash to allow cancellation, since we can check for cancel request between blocks
                                byte[] buffer = new byte[sizeOfBufferOfBlocks];
                                int bytesRead;

                                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0) //read file in blocks
                                {
                                    token.ThrowIfCancellationRequested();
                                    sha512.TransformBlock(buffer, 0, bytesRead, null, 0);
                                }
                                sha512.TransformFinalBlock(Array.Empty<byte>(), 0, 0);

                                byte[] hash = sha512.Hash;
                                return BitConverter.ToString(hash).Replace("-", "").ToLower();
                            }
                        }
                    case HashingAlgorithm.RIPEMD160:
                        {
                            using (RIPEMD160 ripeMD160 = RIPEMD160.Create())
                            using (FileStream stream = File.OpenRead(filename))
                            {
                                //Using TransformBlock instead of ComputeHash to allow cancellation, since we can check for cancel request between blocks
                                byte[] buffer = new byte[sizeOfBufferOfBlocks];
                                int bytesRead;

                                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0) //read file in blocks
                                {
                                    token.ThrowIfCancellationRequested();
                                    ripeMD160.TransformBlock(buffer, 0, bytesRead, null, 0);
                                }
                                ripeMD160.TransformFinalBlock(Array.Empty<byte>(), 0, 0);

                                byte[] hash = ripeMD160.Hash;
                                return BitConverter.ToString(hash).Replace("-", "").ToLower();
                            }
                        }
                    case HashingAlgorithm.CRC32:
                        using (FileStream stream = File.OpenRead(filename))
                        {
                            uint crc = 0xFFFFFFFF;
                            int currentByte;
                            while ((currentByte = stream.ReadByte()) != -1)
                            {
                                token.ThrowIfCancellationRequested();
                                crc ^= (uint)currentByte;
                                for (int i = 0; i < 8; i++)
                                    crc = (crc >> 1) ^ (0xEDB88320 & (uint)-(crc & 1));
                            }
                            crc = ~crc;
                            return crc.ToString("x8"); //lowercase Hex string
                        }
                    default: return "error";
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("File Checksum inside hasher.cs was cancelled.");
                return "cancelled";
            }
            catch (Exception ex)
            {
                Console.WriteLine("File Checksum inside hasher.cs has threw error. " + ex.Message);
                return "error";
            }
        }

        #endregion //end Checksum

        #region SaltAndPepperLogic

        /// <summary>
        /// Saves salt and pepper based on hashID
        /// </summary>
        /// <param name="hashID"></param>
        /// <param name="salt"></param>
        /// <param name="pepperLength"></param>
        public void SaveSalt(string hashID, string salt, int pepperLength)
        {
            string path = Path.Combine(Settings.DirectoryToHashData, hashID + ".txt");
            Console.WriteLine("Path Save Salt: " + path);
            using (StreamWriter writer = new StreamWriter(path))
            {
                if (!String.IsNullOrEmpty(salt)) writer.WriteLine("salt==" + salt);
                if (pepperLength > 0) writer.WriteLine("pepperLength==" + pepperLength);
            }
        }


        /// <summary>
        /// Loads salt and pepper based on hashID
        /// </summary>
        /// <param name="hashID"></param>
        /// <param name="salt"></param>
        /// <param name="pepperLenght"></param>
        public void LoadSalt(string hashID, out string salt, out int pepperLenght)
        {
            salt = null;
            pepperLenght = -1;
            try
            {
                string path = Path.Combine(Settings.DirectoryToHashData, hashID + ".txt");
                using (StreamReader reader = new StreamReader(path))
                {
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        //Everything after the first "==" is the value (salt can contain "==" itself)
                        if (line.StartsWith("salt==")) salt = line.Substring("salt==".Length);
                        else if (line.StartsWith("pepperLength==") && int.TryParse(line.Substring("pepperLength==".Length), out int parsedLength)) pepperLenght = parsedLength;
                    }
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(Languages.Translate(Languages.L.ThisHashidFileDoesNotExist), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                salt = null;
                pepperLenght = -1;
                MessageBox.Show(Languages.Translate(Languages.L.CouldNotReadTheContentsOfThisFile) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Checks if salt and pepper was used
        /// </summary>
        /// <param name="isSaltUsed"></param>
        /// <param name="isPepperUsed"></param>
        /// <param name="salt">Is empty if isSaltUsed is false</param>
        /// <param name="pepper">Is 0 if isPepperUsed is false</param>
        /// <returns></returns>
        public bool IsUsingSaltAndPepper(out bool isSaltUsed, out bool isPepperUsed, out string salt, out string pepper)
        {
            salt = "";
            pepper = "";
            isSaltUsed = false;
            isPepperUsed = false;
            LastSaltPepperDialogCancelled = false;
            if (Settings.UseSalt || Settings.UsePepper)
            {
                using (SaltAndPepperSetup saltAndPepperQuestion = new SaltAndPepperSetup())
                {
                    // Show dialog and handle result
                    if (saltAndPepperQuestion.ShowDialog() == DialogResult.OK)
                    {
                        saltAndPepperQuestion.GetSaltPepperInformation(
                            out bool generateSalt,
                            out int saltLength,
                            out string ownSalt,
                            out bool generatePepper,
                            out int pepperLength,
                            out string ownPepper,
                            out string hashID
                        );
                        //Salt
                        if (generateSalt)
                        {
                            salt = GenerateSalt(saltLength);
                            isSaltUsed = true;
                            //Console.WriteLine("IsUsingSaltAndPepper SALT: " + salt);                            
                        }
                        else if (!string.IsNullOrEmpty(ownSalt))
                        {
                            salt = ownSalt;
                            isSaltUsed = true;
                        }

                        //Pepper
                        if (generatePepper)
                        {
                            pepper = GeneratePepper(pepperLength);
                            isPepperUsed = true;
                            //Console.WriteLine("IsUsingSaltAndPepper PEPPER: " + pepper);
                        }
                        else if (!string.IsNullOrEmpty(ownPepper))
                        {
                            pepper = ownPepper;
                            isPepperUsed = true;
                        }
                        if (isSaltUsed || isPepperUsed)
                        {
                            if (!String.IsNullOrEmpty(hashID)) SaveSalt(hashID, salt, pepper.Length);
                            return true;
                        }
                        else return false;
                    }
                    LastSaltPepperDialogCancelled = true;
                    return false; //Dialog Canceled
                }
            }
            return false;
        }


        /// <summary>
        /// Retuns if salt and pepper was used, also hashID
        /// </summary>
        /// <param name="useSalt"></param>
        /// <param name="usePepper"></param>
        /// <param name="salt">Is empty if is useSalt is false</param>
        /// <param name="pepper">Is 0 if usePepper is false</param>
        /// <param name="hashID">Returns hash ID</param>
        /// <returns></returns>
        public bool IsUsingSaltAndPepper(bool useSalt, bool usePepper, out string salt, out string pepper, out string hashID)
        {
            hashID = "";
            salt = "";
            pepper = "";
            LastSaltPepperDialogCancelled = false;
            if (useSalt || usePepper)
            {
                using (SaltAndPepperSetup saltAndPepperQuestion = new SaltAndPepperSetup(useSalt, usePepper))
                {
                    // Show dialog and handle result
                    saltAndPepperQuestion.StartPosition = FormStartPosition.CenterScreen;
                    if (saltAndPepperQuestion.ShowDialog() == DialogResult.OK)
                    {
                        saltAndPepperQuestion.GetSaltPepperInformation(
                            out bool generateSalt,
                            out int saltLength,
                            out string ownSalt,
                            out bool generatePepper,
                            out int pepperLength,
                            out string ownPepper,
                            out hashID
                        );
                        //Salt
                        if (generateSalt)
                        {
                            salt = GenerateSalt(saltLength);
                            Console.WriteLine("IsUsingSaltAndPepper SALT: " + salt);
                        }
                        else if (!string.IsNullOrEmpty(ownSalt))
                        {
                            salt = ownSalt;
                        }

                        //Pepper
                        if (generatePepper)
                        {
                            pepper = GeneratePepper(pepperLength);
                            Console.WriteLine("IsUsingSaltAndPepper PEPPER: " + pepper);
                        }
                        else if (!string.IsNullOrEmpty(ownPepper))
                        {
                            pepper = ownPepper;
                        }
                        if (String.IsNullOrEmpty(salt) && String.IsNullOrEmpty(pepper)) return false; //Nothing was entered or generated
                        if (!String.IsNullOrEmpty(hashID)) SaveSalt(hashID, salt, pepper.Length);
                        return true; //Everything is fine
                    }
                    LastSaltPepperDialogCancelled = true;
                    return false; //Dialog Canceled
                }
            }
            return false; //Do not use Salt/Pepper
        }


        /// <summary>
        /// Retuns if salt and pepper was used. Inputs custom hashID
        /// </summary>
        /// <param name="useSalt"></param>
        /// <param name="usePepper"></param>
        /// <param name="customHashID"></param>
        /// <param name="salt">Is empty if useSalt is false</param>
        /// <param name="pepper">Is 0 if usePepper is false</param>
        /// <param name="hashID"></param>
        /// <returns></returns>
        public bool IsUsingSaltAndPepper(bool useSalt, bool usePepper, string customHashID, out string salt, out string pepper, out string hashID)
        {
            hashID = "";
            salt = "";
            pepper = "";
            LastSaltPepperDialogCancelled = false;
            if (useSalt || usePepper)
            {
                using (SaltAndPepperSetup saltAndPepperQuestion = new SaltAndPepperSetup(useSalt, usePepper, customHashID))
                {
                    // Show dialog and handle result
                    if (saltAndPepperQuestion.ShowDialog() == DialogResult.OK)
                    {
                        saltAndPepperQuestion.GetSaltPepperInformation(
                            out bool generateSalt,
                            out int saltLength,
                            out string ownSalt,
                            out bool generatePepper,
                            out int pepperLength,
                            out string ownPepper,
                            out hashID
                        );
                        //Salt
                        if (generateSalt)
                        {
                            salt = GenerateSalt(saltLength);
                            //Console.WriteLine("IsUsingSaltAndPepper SALT: " + salt);
                        }
                        else if (!string.IsNullOrEmpty(ownSalt))
                        {
                            salt = ownSalt;
                        }

                        //Pepper
                        if (generatePepper)
                        {
                            pepper = GeneratePepper(pepperLength);
                            //Console.WriteLine("IsUsingSaltAndPepper PEPPER: " + pepper);
                        }
                        else if (!string.IsNullOrEmpty(ownPepper))
                        {
                            pepper = ownPepper;
                        }
                        if (String.IsNullOrEmpty(salt) && String.IsNullOrEmpty(pepper)) return false; //Nothing was entered or generated
                        if (!String.IsNullOrEmpty(hashID)) SaveSalt(hashID, salt, pepper.Length);
                        return true; //Everything is fine
                    }
                    LastSaltPepperDialogCancelled = true;
                    return false; //Dialog Canceled
                }
            }
            return false; //Do not use Salt/Pepper
        }


        /// <summary>
        /// Checks if pepper was used and returns it
        /// </summary>
        /// <param name="originalText"></param>
        /// <param name="hashedText"></param>
        /// <param name="length">Expected lenght of the pepper</param>
        /// <param name="algorithm"></param>
        /// <param name="pepper"></param>
        /// <returns></returns>
        public bool CheckPepper(string originalText, string hashedText, int length, HashingAlgorithm algorithm, out string pepper)
        {
            pepper = "";

            if (length <= 0 || length > MaxPepperLengthToCheck) //256^n candidates, longer pepper would take forever (and overflow)
            {
                return false;
            }
            //Generate usable ASCII        
            List<char> usableChars = new List<char>();
            for (int i = 0; i <= 255; i++)
            {
                usableChars.Add((char)i);
            }

            long totalCombinations = (long)Math.Pow(usableChars.Count, length);
            for (long i = 0; i < totalCombinations; i++) // Finding Pepper
            {
                StringBuilder pepperTestBuilder = new StringBuilder();
                long tempIndex = i;

                for (int j = 0; j < length; j++) // Build the next pepper
                {
                    pepperTestBuilder.Insert(0, usableChars[(int)(tempIndex % usableChars.Count)]);
                    tempIndex /= usableChars.Count;
                }

                string pepperTest = pepperTestBuilder.ToString();
                if (Hash(originalText + pepperTest, algorithm) == hashedText)
                {
                    pepper = pepperTest;
                    return true; // Found match
                }
            }
            return false;
        }

        #endregion
   
    }
}
