/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Main script for RainbowTableAttack logic
 *@file: RainbowTableAttack.cs
 */

using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HashTester
{
    public class RainbowTableAttack
    {
        //private
        private ConcurrentBag<string> logOutput = new ConcurrentBag<string>();
        private long linesProcessed = 0;
        private long totalLinesInFile = 0;
        private long attempts = 0;
        private Stopwatch stopwatch = new Stopwatch();
        private bool ranOutOfAttempts =  false;
        private bool ranOutOfTime = false;
        CancellationTokenSource abortToken = new CancellationTokenSource(); //Token to cancel the operation
        private Hasher hasher = new Hasher(); //Hashes lines of a plain-text wordlist

        #region GetAndSet
        public CancellationTokenSource CancellationTokenSource { get; private set; }
        public bool UseStopTimer { get; set; }
        public long TotalLinesInFile
        {
            get { return totalLinesInFile; }
            private set { totalLinesInFile = value; }
        }
        public ConcurrentBag<string> LogOutput => logOutput;
        public string FoundPassword { get; private set; } = "";
        public long FoundPasswordAtLine { get; private set; } = -1;
        public long LinesProcessed
        {
            get { return Interlocked.Read(ref linesProcessed); }
        }
        public Stopwatch Stopwatch
        {
            get { return stopwatch; }
        }
        public bool RanOutOfAttempts
        {
            get { return ranOutOfAttempts; }
            private set { ranOutOfAttempts = value; }
        }
        public bool RanOutOfTime
        {
            get { return ranOutOfTime; }
            private set { ranOutOfTime = value; }
        }

        public long Attempts
        {
            get { return attempts; }
            private set { attempts = value; }
        }

        public bool FoundPasswordBool { get; private set; }

        #endregion

        /// <summary>
        /// Cancels the operation
        /// </summary>
        public void Abort()
        {
            abortToken.Cancel();
        }

        /// <summary>
        /// returns if the operation was a success, use FoundPasswordBool to know if it has been found
        /// </summary>
        /// <param name="userInputHash">Input hash</param>
        /// <param name="fileAlgorithm">What algorithm is the file in</param>
        /// <param name="desiredAlgorithm">What algoritm wants to be</param>
        /// <param name="fileName">Path to the file</param>
        /// <param name="inputFileIsInPlainText">Is input file in plain text or hashed</param>
        /// <param name="token">Cancellation Token</param>
        /// <param name="timeToStopAttack">Time set (0 means never)</param>
        /// <param name="maxAttempts">Max attempts (0 means no limit)</param>
        /// <returns></returns>
        private Task<bool> SingleThreadRainbowTableAttack(
            string userInputHash,
            Hasher.HashingAlgorithm fileAlgorithm,
            Hasher.HashingAlgorithm desiredAlgorithm,
            string fileName,
            bool inputFileIsInPlainText,
            CancellationTokenSource token,
            long timeToStopAttack,
            long maxAttempts)
        {
            try
            {
                FoundPassword = "";
                FoundPasswordBool = false;
                FoundPasswordAtLine = -1;
                bool foundMatch = false;
                bool useTimeToStop = true;
                bool useMaxAttempts = true;
                if (timeToStopAttack <= 0) useTimeToStop = false;
                if (maxAttempts <= 0) useMaxAttempts = false;

                linesProcessed = 0;
                using (StreamReader reader = new StreamReader(fileName))
                {
                    while (!reader.EndOfStream)
                    {
                        Attempts++;
                        if (token.IsCancellationRequested) break;
                        if (useTimeToStop && Stopwatch.ElapsedMilliseconds / 1000 > timeToStopAttack)
                        {
                            ranOutOfTime = true;
                            break;
                        }
                        if (useMaxAttempts && Attempts > maxAttempts)
                        {
                            RanOutOfAttempts = true;
                            break;
                        }
                        string fullLine = reader.ReadLine();
                        foundMatch = ProcessLine(fullLine, userInputHash, desiredAlgorithm, inputFileIsInPlainText, ref linesProcessed);

                        if (foundMatch)
                        {
                            Console.WriteLine("Found Match");
                            FoundPasswordBool = true;
                            FoundPassword = inputFileIsInPlainText ? fullLine : fullLine.Substring(0, fullLine.LastIndexOf('=')); //The password may contain '=', the hash does not
                            FoundPasswordAtLine = inputFileIsInPlainText ? linesProcessed : linesProcessed - 1; //-1 because the first line of a rainbow table is the algorithm
                            break;
                        }
                    }
                }
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Rainbow Table Attack Single Thread error: " + ex.Message);
                return Task.FromResult(false);
            }
        }

        /// <summary>
        /// Tries one single line
        /// </summary>
        /// <param name="line"></param>
        /// <param name="userInputHash"></param>
        /// <param name="desiredAlgorithm"></param>
        /// <param name="inputFileIsInPlainText"></param>
        /// <param name="linesProcessed"></param>
        /// <returns></returns>
        private bool ProcessLine(
            string line,
            string userInputHash,
            Hasher.HashingAlgorithm desiredAlgorithm,
            bool inputFileIsInPlainText,
            ref long linesProcessed)
        {
            if (string.IsNullOrWhiteSpace(line)) return false;
            string hashedLine;
            if (inputFileIsInPlainText)
            {
                hashedLine = hasher.Hash(line, desiredAlgorithm); //Plain text needs to be hashed first
            }
            else
            {
                int separatorIndex = line.LastIndexOf('='); //The password may contain '=', the hash does not
                if (separatorIndex < 0) return false; //Not a "password=hash" line
                hashedLine = line.Substring(separatorIndex + 1).Trim();
            }
            Interlocked.Increment(ref linesProcessed);
            //Console.WriteLine(hashedLine +  " == " +  userInputHash);
            return string.Equals(hashedLine, userInputHash, StringComparison.OrdinalIgnoreCase);
        }        


        /// <summary>
        /// Tries to get the algorithm from the input file
        /// </summary>
        /// <param name="line"></param>
        /// <param name="inputFileIsInPlainText"></param>
        /// <param name="continueTheAttack">Returns false if the file is not a rainbow table file</param>
        /// <param name="fileAlgorithm">Returns what the algorithm is</param>
        private void GetFileAlgorithm(
            string line,
            out bool inputFileIsInPlainText,
            out bool continueTheAttack,
            out Hasher.HashingAlgorithm fileAlgorithm)
        {
            fileAlgorithm = Hasher.HashingAlgorithm.CRC32;
            inputFileIsInPlainText = false;
            try
            {
                inputFileIsInPlainText = !line.Contains("==");
                continueTheAttack = true;
                if (!inputFileIsInPlainText)
                {
                    LogOutput.Add(Languages.Translate(Languages.L.FileIsAlreadyARainbowTable));
                    string[] algorithmText = line.Split(new string[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                    if (algorithmText.Length < 2)
                    {
                        continueTheAttack = false;
                        return;
                    }
                    Enum.TryParse(algorithmText[1], out fileAlgorithm);
                    Console.WriteLine("Algorithm: " + fileAlgorithm);
                }
                else
                {
                    LogOutput.Add(Languages.Translate(Languages.L.FileIsNotARainbowTable));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                continueTheAttack = false;
                return;
            }
        }

        /// <summary>
        /// Unused piece of code
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="userAlgorithm"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task<(bool Success, string[] TempFilesPath)> SplitFile(string fileName, string userAlgorithm, CancellationTokenSource token)
        {
            long totalLinesInFile = File.ReadLines(fileName).LongCount();
            long linesPerThread = totalLinesInFile / FormManagement.NumberOfThreadsToUse();
            string[] tempFilesPath = new string[FormManagement.NumberOfThreadsToUse()];

            try
            {
                Console.WriteLine("Splitting file into multiple parts");

                for (int i = 0; i < FormManagement.NumberOfThreadsToUse(); i++)
                {
                    tempFilesPath[i] = Path.Combine(Path.GetDirectoryName(fileName), $"rainbowTableTemp-{userAlgorithm}-{i}.txt");
                }

                using (StreamReader readerInput = new StreamReader(fileName))
                {
                    StreamWriter[] writers = new StreamWriter[FormManagement.NumberOfThreadsToUse()];
                    try
                    {
                        for (int i = 0; i < FormManagement.NumberOfThreadsToUse(); i++)
                        {
                            writers[i] = new StreamWriter(tempFilesPath[i]);
                        }

                        long currentLine = 0;
                        string line;

                        while ((line = await readerInput.ReadLineAsync()) != null) // Asynchronní čtení řádku
                        {
                            if (token.IsCancellationRequested)
                            {
                                DeleteAllTempFiles(tempFilesPath);
                                return (false, tempFilesPath);
                            }

                            int threadIndex = (int)(currentLine / linesPerThread);
                            if (threadIndex >= FormManagement.NumberOfThreadsToUse()) threadIndex = FormManagement.NumberOfThreadsToUse() - 1;

                            await writers[threadIndex].WriteLineAsync(line); // Asynchronní zápis
                            currentLine++;
                        }
                    }
                    finally
                    {
                        foreach (StreamWriter writer in writers)
                        {
                            if (writer != null) writer.Close();
                        }
                    }
                }
                return (true, tempFilesPath);
            }
            catch (Exception ex)
            {
                DeleteAllTempFiles(tempFilesPath);
                Console.WriteLine("ERROR: while splitting file in rainbowTableAttack: " + ex.Message);
                return (false, tempFilesPath);
            }
        }


        /// <summary>
        /// Deletes all temporary files
        /// </summary>
        /// <param name="paths"></param>
        private void DeleteAllTempFiles(string[] paths)
        {
            foreach (string path in paths)
            {
                DeleteTempFile(path);
            }
        }

        /// <summary>
        /// Deletes one file
        /// </summary>
        /// <param name="path"></param>
        private void DeleteTempFile(string path)
        {
            if (File.Exists(path)) File.Delete(path);
        }

        /// <summary>
        /// Resets values for next operation
        /// </summary>
        private void ResetValues()
        {
            stopwatch = new Stopwatch();
            RanOutOfTime = false;
            RanOutOfAttempts = false;
            Attempts = 0;
            logOutput = new ConcurrentBag<string>();
            FoundPassword = "";
            FoundPasswordAtLine = -1;
            FoundPasswordBool = false;
            linesProcessed = 0;
            abortToken = new CancellationTokenSource();
        }

        //Public


        /// <summary>
        /// Performs a Tasked Rainbow attack
        /// </summary>
        /// <param name="fileName">File path to Rainbow Table</param>
        /// <param name="userInputHash">Hash</param>
        /// <param name="userAlgorithm">What algoritm the hash is in</param>
        /// <param name="timeToStopAttack">Limit to time is not used if its 0</param>
        /// <param name="maxAttempts">Limit to attempts is not used if its 0</param>
        /// <returns></returns>
        public async Task<bool> PerformRainbowAttack(string fileName, string userInputHash, Hasher.HashingAlgorithm userAlgorithm, long timeToStopAttack, long maxAttempts)
        {
            try
            {
                ResetValues();
                userInputHash = (userInputHash ?? "").Trim();
                stopwatch.Restart();
                //First Line
                string firstLine = "";
                long tempTotalLinesInFile = 0;
                using (StreamReader reader = new StreamReader(fileName))
                {
                    firstLine = reader.ReadLine(); // Reads only the first line
                    while (!reader.EndOfStream) //reads all lines
                    {
                        reader.ReadLine();
                        tempTotalLinesInFile++;
                    }
                }
                TotalLinesInFile = tempTotalLinesInFile;
                if (String.IsNullOrEmpty(firstLine)) return false;
                //Console.WriteLine("First line Detected");
                GetFileAlgorithm(firstLine, out bool inputFileIsInPlainText, out bool continueTheAttack, out Hasher.HashingAlgorithm fileAlgorithm);
                if (!inputFileIsInPlainText && fileAlgorithm != userAlgorithm) //A plain-text file has no algorithm, it is hashed with the selected one
                {
                    WrongAlgorithms(fileAlgorithm.ToString(), userAlgorithm.ToString());
                    //Console.WriteLine("Wrong algorithm");
                    return false;
                }
                if (!continueTheAttack) return false;

                #region R.I.P. MultiThreading in Rainbow Table Attack (????–2025)
                //Here lies the great MultiThreading,
                //Slain by the merciless hand of "Just Make It Simpler".

                //He tried to divide and conquer,
                //Yet was conquered himself by "SingleThread Supremacy".

                //May his threads rest in pieces,
                //Forever lost in the void of "Not Worth It".

                //Gone but not forgotten—
                //Except in production, where he’s very much forgotten.

                //Press F to pay respects.
                //-ChatGPT on 25.03.2025 21:23:15
                #endregion

                Task task = Task.Run(async () =>
                {
                    if(!await SingleThreadRainbowTableAttack(userInputHash, fileAlgorithm, userAlgorithm, fileName, inputFileIsInPlainText, abortToken, timeToStopAttack, maxAttempts))
                    {
                        abortToken.Cancel();
                    }
                });
                await task;
                if (abortToken.IsCancellationRequested)
                {
                    Console.WriteLine("Cancellation token");
                    stopwatch.Stop();
                    return false;
                }
                //Console.WriteLine("All Tasks are done");
                stopwatch.Stop();
                return true;
            }
            catch (Exception ex)
            {                
                MessageBox.Show(Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message);
                return false;
            }
        }


        /// <summary>
        /// Resets log
        /// </summary>
        public void LogReset()
        {
            logOutput = new ConcurrentBag<string>();
        }

        /// <summary>
        /// What spaghetti is this
        /// </summary>
        /// <returns></returns>
        public bool CancelTokenActive()
        {
            if (abortToken.IsCancellationRequested) return true;
            else return false;
        }


        /// <summary>
        /// Hates you for using a wrong rainbow table
        /// </summary>
        /// <param name="fileAlgo"></param>
        /// <param name="userAlgo"></param>
        private void WrongAlgorithms(string fileAlgo, string userAlgo)
        {
            FoundPassword = "";
            FoundPasswordBool = false;
            FoundPasswordAtLine = -1;
            string s = Languages.Translate(Languages.L.FileIsHashedWith) + " " + fileAlgo + " " + Languages.Translate(Languages.L.ButTheUserWants) + " " + userAlgo + ". " + Languages.Translate(Languages.L.TheAlgorithmsNeedsToBeTheSameCancellingAttack);
            LogOutput.Add(s);
            MessageBox.Show(s, Languages.Translate(Languages.L.Abandoned), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }        
    }
}
