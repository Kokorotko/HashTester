/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Script for dictionary attack for PasswordForm
 *@file: DictionaryAttack.cs
 *@note: Can be used as a standalone script.
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Threading;
using System.Windows.Forms;

namespace HashTester
{
    /// <summary>
    /// Main class for simulating dictionary attack
    /// </summary>
    public class DictionaryAttack
    {
        private List<string> logOutput = new List<string>();
        private bool[] foundMatch; //An array for multiple runs at the same time
        private long[] lineFoundMatch;
        private long linesInTXT = 0;
        private long currentLine = 0;
        private string[] foundPassword;
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(); //Token to cancel the operation mid-work
        Stopwatch stopwatch = new Stopwatch(); //For knowing how long the script took

        #region GetSet

        public bool UserAbandoned
        {
            get { return cancellationTokenSource.Token.IsCancellationRequested; }
        }
        public bool[] FoundMatch
        {
            get
            {
                return foundMatch;
            }
        }

        public string[] FoundPassword
        {
            get
            {
                return foundPassword;
            }
        }

        public long[] LineFoundMatch
        {
            get
            {
                return lineFoundMatch;
            }
        }

        public List<string> LogOutput
        {
            get
            {
                return logOutput;
            }
        }

        public Stopwatch Stopwatch
        {
            get
            {
                return stopwatch;
            }
        }

        public long LinesInTXT
        {
            get { return linesInTXT; }
            private set { linesInTXT = value; }
        }

        public int Progress
        {
            get
            {
                if (LinesInTXT == 0) return 0;
                int temp = (int)(CurrentLine / (double)LinesInTXT * 100);
                if (temp > 100) return 100;
                else if (temp < 0) return 0;
                else return temp;
            }
        }


        public long CurrentLine
        {
            get { return currentLine; }
            private set { currentLine = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Resets Dictionary attack Value
        /// </summary>
        private void ResetValue()
        {
            lock (logOutput) { logOutput.Clear(); }
            stopwatch.Reset();
            LinesInTXT = 0;
            CurrentLine = 0;
            cancellationTokenSource = new CancellationTokenSource();
        }

        /// <summary>
        /// Resets and prepares arrays for next attack
        /// </summary>
        /// <param name="index">Number of attacks going for at the same time</param>
        private void ResetVar(int index)
        {
            foundMatch = new bool[index];
            lineFoundMatch = new long[index];
            foundPassword = new string[index];
            //NULL the arrays
            for (int i = 0; i < index; i++)
            {
                foundPassword[i] = "";
                FoundMatch[i] = false;
                lineFoundMatch[i] = -1;
            }
        }

        /// <summary>
        /// Similar to PasswordFinder, but finds using a hash
        /// </summary>
        /// <param name="fullPathToTXT"></param>
        /// <param name="hashes"></param>
        /// <param name="hashingAlgorithm"></param>
        public void MultiplePasswordBreaker(string fullPathToTXT, string[] hashes, Hasher.HashingAlgorithm hashingAlgorithm)
        {
            ResetValue();
            ResetVar(hashes.Count()); //Before anything can fail, so the result arrays always match the input
            hashes = hashes.Select(h => (h ?? "").Trim().ToLowerInvariant()).ToArray(); //Hasher returns lowercase hex
            try
            {
                using (StreamReader reader = new StreamReader(fullPathToTXT)) //Missing or locked file is caught below
                {
                    Hasher hasher = new Hasher();
                    LinesInTXT = CountNumberOfLinesInFile(fullPathToTXT);
                    stopwatch.Start();
                    //read the file
                    while (!reader.EndOfStream && !UserAbandoned)
                    {
                        CurrentLine++;
                        string line = reader.ReadLine();
                        string tempHash = hasher.Hash(line, hashingAlgorithm);
                        for (int i = 0; i < hashes.Count(); i++)
                        {
                            //dont search already found passwords
                            if (!FoundMatch[i])
                            {
                                if (hashes[i] == tempHash) //Check if the hashes are the same (found the password)
                                {
                                    lineFoundMatch[i] = CurrentLine;
                                    foundMatch[i] = true;
                                    foundPassword[i] = "'" + line + "' (" + tempHash + ")";
                                    lock (logOutput) { logOutput.Add(Languages.Translate(Languages.L.Found) + " " + FoundPassword[i] +  " " + Languages.Translate(Languages.L.OnLine) + ": " + CurrentLine); }
                                    if (Array.TrueForAll(FoundMatch, value => value)) //If every bool in array is true ==> found all passwords
                                    {
                                        stopwatch.Stop();
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    //didnt find the password
                    stopwatch.Stop();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                stopwatch.Stop();
                return;
            }
        }

        /// <summary>
        /// Finds password from a .txt file, supports multiple inputs at the same time
        /// </summary>
        /// <param name="fullPathToTXT"></param>
        /// <param name="passwords"></param>
        public void MultiplePasswordFinder(string fullPathToTXT, string[] passwords)
        {
            ResetValue();
            ResetVar(passwords.Count()); //Before anything can fail, so the result arrays always match the input
            try
            {
                using (StreamReader reader = new StreamReader(fullPathToTXT)) //Missing or locked file is caught below
                {
                    stopwatch.Start();
                    LinesInTXT = CountNumberOfLinesInFile(fullPathToTXT);
                    while (!reader.EndOfStream && !UserAbandoned)
                    {
                        CurrentLine++;
                        string line = reader.ReadLine();
                        for (int i = 0; i < passwords.Count(); i++)
                        {
                            if (!FoundMatch[i]) //optimalization
                            {
                                if (passwords[i] == line)
                                {
                                    lineFoundMatch[i] = CurrentLine;
                                    foundMatch[i] = true;
                                    foundPassword[i] = line;
                                    lock (logOutput) { logOutput.Add(Languages.Translate(Languages.L.Found) + " " + FoundPassword[i] + " " + Languages.Translate(Languages.L.OnLine) + ": " + CurrentLine); }
                                    if (Array.TrueForAll(FoundMatch, value => value)) //If every bool in array is true ==> found all passwords
                                    {
                                        stopwatch.Stop();
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    stopwatch.Stop();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                stopwatch.Stop();
                return;
            }
        }


        /// <summary>
        /// Returns a value of number of lines in a file
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public long CountNumberOfLinesInFile(string filePath) //Use In Every Fucking Possible Instance
        {
            long numberOfLines = 0;
            using (StreamReader reader = new StreamReader(filePath))
            {
                while (!reader.EndOfStream)
                {
                    numberOfLines++;
                    reader.ReadLine();
                }
            }
            return numberOfLines;
        }

        /// <summary>
        /// Cancels the search
        /// </summary>
        public void Abort()
        {
            cancellationTokenSource.Cancel();
        }

        #endregion
    }
}
