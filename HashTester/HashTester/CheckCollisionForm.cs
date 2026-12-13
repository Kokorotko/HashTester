/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Small UI Form for Checking collisions
 *@file: CheckCollisionForm.cs
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace HashTester
{
    public partial class CheckCollisionForm : Form
    {
        public CheckCollisionForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Enum options for collisions format
        /// </summary>
        public enum CollisionDetectionFormat
        {
            HEX,
            STRING,
            BIN
        }
        Hasher.HashingAlgorithm hashingAlgorithm = Hasher.HashingAlgorithm.CRC32;

        /// <summary>
        /// Checks hash collisions based on text
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            //Check for text
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterValidInputIntoText01), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterValidInputIntoText02), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            //What format is the text
            CollisionDetectionFormat collisionDetectionFormat = CollisionDetectionFormat.STRING;
            if (radioButtonHex.Checked) collisionDetectionFormat = CollisionDetectionFormat.HEX;
            else if (radioButtonBinary.Checked) collisionDetectionFormat = CollisionDetectionFormat.BIN;
            if (!CheckCollision(hashingAlgorithm, textBox1.Text, textBox2.Text, collisionDetectionFormat)) textBox1.Focus(); //Invalid input
        }

        /// <summary>
        /// Selector for current hashing algorithm
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hashSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            hashingAlgorithm = (Hasher.HashingAlgorithm)hashSelector.SelectedIndex;
        }

        private void CheckCollisionForm_Load(object sender, EventArgs e)
        {
            this.Name = Languages.Translate(Languages.L.CollisionChecker);
            hashSelector.SelectedIndex = hashSelector.Items.Count - 1; //show CRC32 the last one
            FormManagement.LoadForm(this);
            #region Languages
            groupBox1.Text = Languages.Translate(Languages.L.InputFormat);
            radioButtonString.Text = Languages.Translate(Languages.L.String);
            radioButtonHex.Text = Languages.Translate(Languages.L.Hex);
            radioButtonBinary.Text = Languages.Translate(Languages.L.Binary);
            labelText.Text = Languages.Translate(Languages.L.Text) + "1";
            labelText2.Text = Languages.Translate(Languages.L.Text) + "2";
            buttonCheck.Text = Languages.Translate(Languages.L.Check);
            buttonClose.Text = Languages.Translate(Languages.L.GoBack);
            buttonTakeTXT.Text = Languages.Translate(Languages.L.CheckACollisionFromATxt);
            #endregion
        }


        /// <summary>
        /// Checks if two inputs generate a hash colision
        /// </summary>
        /// <param name="hashAlgorithm">Used hash algorithm</param>
        /// <param name="text01">String based input one</param>
        /// <param name="text02">String based input two</param>
        /// <param name="format">If input is a string, BIN or HEX</param>
        /// <returns>False if the input could not be converted (nothing was compared)</returns>
        private bool CheckCollision(Hasher.HashingAlgorithm hashAlgorithm, string text01, string text02, CollisionDetectionFormat format)
        {
            Hasher hasher = new Hasher();
            string hash01 = "", hash02 = "";
            bool sameInput; //Two identical inputs always have the same hash, that is not a collision
            if (format == CollisionDetectionFormat.HEX || format == CollisionDetectionFormat.BIN)
            {
                byte[] temp, temp2;
                if (format == CollisionDetectionFormat.HEX)
                {
                    temp = ConvertHexToBytes(text01);
                    temp2 = ConvertHexToBytes(text02);
                }
                else
                {
                    temp = ConvertBinToByte(text01);
                    temp2 = ConvertBinToByte(text02);
                }
                if (temp == null || temp2 == null)
                {
                    MessageBox.Show(Languages.Translate(Languages.L.CouldNotConvertInputToString), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                hash01 = hasher.Hash(temp, hashAlgorithm); //Bytes are hashed as they are
                hash02 = hasher.Hash(temp2, hashAlgorithm);
                sameInput = temp.SequenceEqual(temp2);
            }
            else //string
            {
                hash01 = hasher.Hash(text01, hashAlgorithm);
                hash02 = hasher.Hash(text02, hashAlgorithm);
                sameInput = string.Equals(text01, text02, StringComparison.Ordinal);
            }
            if (hash01 == hash02 && !sameInput)
            {
                string s = Languages.Translate(Languages.L.CollisionDetected) + Environment.NewLine +
                    Languages.Translate(Languages.L.Text) + "01: " + text01.Substring(0, Math.Min(text01.Length, 256)) + Environment.NewLine +
                    Languages.Translate(Languages.L.Text) + "02: " + text02.Substring(0, Math.Min(text02.Length, 256)) + Environment.NewLine +
                    Languages.Translate(Languages.L.CommonHash) + ": " + hash01;
                MessageBox.Show(s, Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string s = Languages.Translate(Languages.L.InputTextsDoNotCollide) + Environment.NewLine +
                    Languages.Translate(Languages.L.Hash) + "01: " + hash01 + Environment.NewLine +
                    Languages.Translate(Languages.L.Hash) + "02: " + hash02;
                MessageBox.Show(s, Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return true;
        }

        #region Convertors

        /// <summary>
        /// Converts hex to bytes
        /// </summary>
        /// <param name="hex">text in hex</param>
        /// <returns>Bytes, or null if the hex is not valid (odd number of digits, invalid characters)</returns>
        private byte[] ConvertHexToBytes(string hex)
        {
            if (!TryNormalizeHex(hex, out string formattedHex) || formattedHex.Length == 0 || formattedHex.Length % 2 != 0) return null;
            byte[] bytes = new byte[formattedHex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(formattedHex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }

        /// <summary>
        /// Converts hex to string
        /// </summary>
        /// <param name="hex">text in hex</param>
        /// <returns>text in string</returns>
        private string ConvertHexToString(string hex)
        {
            if (!TryNormalizeHex(hex, out string formattedHex)) return "error";
            try
            {
                StringBuilder result = new StringBuilder();
                for (int i = 0; i < formattedHex.Length; i += 2)
                {
                    string hexPair = formattedHex.Substring(i, 2);
                    byte byteValue = Convert.ToByte(hexPair, 16);
                    result.Append((char)byteValue);
                }
                return result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "error";
            }

    }

    /// <summary>
    /// Tries to remove any separators in hex
    /// </summary>
    /// <param name="hex">Input hex</param>
    /// <param name="formattedHex">Output hex</param>
    /// <returns></returns>
    public static bool TryNormalizeHex(string hex, out string formattedHex)
        {
            try
            {
                char[] separator = { ' ', '-', '-' };
                formattedHex = "error";
                string[] parts = hex.Split(separator, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < parts.Length; i++)
                {
                    if (parts[i].Length == 1)
                    {
                        parts[i] = "0" + parts[i]; //add 0
                    }
                }
                formattedHex = string.Join("", parts); //remove empty space
                if (IsValidHex(formattedHex))
                {
                    return true;
                }
                else
                {
                    formattedHex = "error";
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Languages.Translate(Languages.L.CouldNotConvertInputToString) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                formattedHex = "error";
                return false;
            }
        }

        /// <summary>
        /// Checks if HEX is valid
        /// </summary>
        /// <param name="hex">Input text in hex</param>
        /// <returns>True or false</returns>
        public static bool IsValidHex(string hex)
        {
            string validChars = "0123456789abcdefABCDEF ";
            foreach (char c in hex)
            {
                if (!validChars.Contains(c)) return false; //invalid
            }
            return true; //valid
        }

        /// <summary>
        /// Converts binary to bytes
        /// </summary>
        /// <param name="binary">Input text</param>
        /// <returns>Output bytes, or null if the input is not valid binary</returns>
        private byte[] ConvertBinToByte(string binary)
        {
            binary = binary.Replace(" ", "").Replace("-", "");
            if (binary.Length == 0) return null;
            try
            {
                int remainder = binary.Length % 8;
                if (remainder != 0) binary = binary.PadLeft(binary.Length + (8 - remainder), '0'); //make sure its byte friendly
                byte[] bytes = new byte[binary.Length / 8];
                for (int i = 0; i < binary.Length; i += 8)
                {
                    bytes[i / 8] = Convert.ToByte(binary.Substring(i, 8), 2);
                }
                return bytes;
            }
            catch (Exception)
            {
                return null; //CheckCollision tells the user
            }
        }


        #endregion


        /// <summary>
        /// Input for a CheckCollision Method from a .txt file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonTakeTXT_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog soubor = new OpenFileDialog())
            {
                soubor.DefaultExt = ".txt";
                soubor.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                soubor.InitialDirectory = Settings.DirectoryPathToCollisions;
                if (soubor.ShowDialog() == DialogResult.OK)
                {
                    using (StreamReader reader = new StreamReader(soubor.FileName))
                    {
                        Hasher.HashingAlgorithm algorithmTemp = Hasher.HashingAlgorithm.CRC32;
                        CollisionDetectionFormat format = CollisionDetectionFormat.STRING;
                        string textCollision01 = "", textCollision02 = "";
                        bool gotInformation = false;
                        while (!reader.EndOfStream && !gotInformation)
                        {
                            string line = reader.ReadLine();
                            if (!line.StartsWith("//") && !String.IsNullOrEmpty(line))
                            {
                                if (line.StartsWith("Algorithm="))
                                {
                                    string nextLine = line.Remove(0, 10);
                                    Console.WriteLine(nextLine);
                                    switch (nextLine)
                                    {
                                        case "MD5": algorithmTemp = Hasher.HashingAlgorithm.MD5; break;
                                        case "SHA1": algorithmTemp = Hasher.HashingAlgorithm.SHA1; break;
                                        case "SHA256": algorithmTemp = Hasher.HashingAlgorithm.SHA256; break;
                                        case "SHA512": algorithmTemp = Hasher.HashingAlgorithm.SHA512; break;
                                        case "RIPEMD160": algorithmTemp = Hasher.HashingAlgorithm.RIPEMD160; break;
                                        case "CRC32": algorithmTemp = Hasher.HashingAlgorithm.CRC32; break;
                                        default: algorithmTemp = Hasher.HashingAlgorithm.CRC32; break;
                                    }
                                }
                                switch (line)
                                {
                                    case "<STRING>":
                                        {
                                            format = CollisionDetectionFormat.STRING;
                                            textCollision01 = reader.ReadLine();
                                            textCollision02 = reader.ReadLine();
                                            gotInformation = true;
                                            break;
                                        }
                                    case "<BIN>":
                                        {
                                            format = CollisionDetectionFormat.BIN;
                                            textCollision01 = reader.ReadLine();
                                            textCollision02 = reader.ReadLine();
                                            gotInformation = true;
                                            break;
                                        }
                                    case "<HEX>":
                                        {
                                            format = CollisionDetectionFormat.HEX;
                                            textCollision01 = reader.ReadLine();
                                            textCollision02 = reader.ReadLine();
                                            gotInformation = true;
                                            break;
                                        }
                                    default: break;
                                }
                            }
                        }
                        if (gotInformation && !String.IsNullOrEmpty(textCollision01) && !String.IsNullOrEmpty(textCollision02)) CheckCollision(algorithmTemp, textCollision01, textCollision02, format);
                        else MessageBox.Show(Languages.Translate(Languages.L.CouldNotReadTheContentsOfThisFile), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Closes the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
