/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: UI Form for BruteForce, Dictionary and RainbowTable
 *@file: PasswordForm.cs
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
using System.Numerics;
using System.Diagnostics;

namespace HashTester
{
    public partial class PasswordForm : Form
    {
        public PasswordForm()
        {
            InitializeComponent();
        }
        public enum TaskType
        {
            None,
            RainbowTableGenerator,
            RainbowTableAttack,
            DictionaryAttack,
            BruteForceAttack
        }
        //management
        Timer timerDictionary = new Timer();
        Timer timerRainbowTableGen = new Timer();
        Timer timerRainbowTableAttack = new Timer();
        Timer timerBruteForce = new Timer();

        bool taskCurrentlyWorking = false;
        bool userAbortedTheProcess = false;
        TaskType currentTaskType = TaskType.None;
        Hasher.HashingAlgorithm bruteForceAlgorithm = Hasher.HashingAlgorithm.MD5;
        Hasher.HashingAlgorithm rainbowTableAlgorithm = Hasher.HashingAlgorithm.MD5;
        Hasher.HashingAlgorithm dictionaryAlgorithm = Hasher.HashingAlgorithm.MD5;
        Hasher hasher = new Hasher();

        #region FormManagement

        /// <summary>
        /// Sets up the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PasswordForm_Load(object sender, EventArgs e)
        {
            FormManagement.LoadForm(this);
            RockYouRadioButtonsCheck();
            #region Languages
            this.Name = Languages.Translate(Languages.L.PasswordTester);
            this.Text = Languages.Translate(Languages.L.PasswordTester); //Window title (Name is not shown)
            labelAlgorithm.Text = Languages.Translate(Languages.L.Algorithm);
            labelProgressBar.Text = Languages.Translate(Languages.L.ProgressBar);
            buttonCancel.Text = Languages.Translate(Languages.L.AbortTheProcess);
            labelStatAttempts.Text = Languages.Translate(Languages.L.Attempts) + ":";
            labelStatCurrentSpeed.Text = Languages.Translate(Languages.L.CurrentSpeedS) + ":";
            labelStatSpeed.Text = Languages.Translate(Languages.L.AverageSpeedS) + ":";
            labelStatTimer.Text = Languages.Translate(Languages.L.Timer) + ":";
            groupBoxDictionary.Text = Languages.Translate(Languages.L.DictionaryAttack);
            groupBoxTimeToCrack.Text = Languages.Translate(Languages.L.BruteForceTimeEstimator);
            groupBoxRainbowTable.Text = Languages.Translate(Languages.L.RainbowTableAttack);
            groupBoxBruteForce.Text = Languages.Translate(Languages.L.BruteForceAttack);
            //Dictionary Attack
            radioButtonHashedDictionary.Text = Languages.Translate(Languages.L.Hash);
            radioButtonRegularDictionary.Text = Languages.Translate(Languages.L.Normal);
            radioButtonRockYouFull.Text = Languages.Translate(Languages.L.FullVersion);
            radioButtonRockYouShort.Text = Languages.Translate(Languages.L.ShortVersion);
            radioButtonRockYouFullShortShort.Text = Languages.Translate(Languages.L.VeryShortVersion);
            radioButtonRockyouCustom.Text = Languages.Translate(Languages.L.CustomFile);
            //Time to crack calculator
            labelCrackLenght.Text = Languages.Translate(Languages.L.NumberOfChars) + "/" + Languages.Translate(Languages.L.Password);
            labelCrackSpeed.Text = Languages.Translate(Languages.L.SpeedS);
            checkBoxCrackLower.Text = Languages.Translate(Languages.L.Lowercase) + " (26)";
            checkBoxCrackUpper.Text = Languages.Translate(Languages.L.Uppercase) + " (26)";
            checkBoxCrackDigit.Text = Languages.Translate(Languages.L.Digits) + " (10)";
            checkBoxCrackSpecial.Text = Languages.Translate(Languages.L.Specials) + " (33)";
            buttonCrackCalculate.Text = Languages.Translate(Languages.L.Calculate);
            //RainbowTableAttack
            radioButtonRegularRainbowTable.Text = Languages.Translate(Languages.L.Normal);
            radioButtonHashedRainbowTable.Text = Languages.Translate(Languages.L.Hash);
            buttonGenerateRainbowTable.Text = Languages.Translate(Languages.L.GenerateARainbowTable);
            buttonRainbowTableAttack.Text = Languages.Translate(Languages.L.RainbowTableAttack);
            //BruteForceAttack
            buttonBruteForceAttack.Text = Languages.Translate(Languages.L.BruteForceAttack);
            radioButtonRegularBruteForce.Text = Languages.Translate(Languages.L.Normal);
            radioButtonBruteForceHashed.Text = Languages.Translate(Languages.L.Hash);
            labelMaxAttempts.Text = Languages.Translate(Languages.L.MaximumAttempts);
            labelLenght.Text = Languages.Translate(Languages.L.Lenght);
            labelStopTimer.Text = Languages.Translate(Languages.L.StopTimerSec);
            checkBoxUnknownLenghtBruteForce.Text = Languages.Translate(Languages.L.UnknownLenght);
            checkBoxHexOutputBruteForce.Text = Languages.Translate(Languages.L.DisplayPasswordAsHex);
            groupBoxUI.Text = Languages.Translate(Languages.L.Ui);
            checkBoxLowerCase.Text = Languages.Translate(Languages.L.Lowercase) + " (26)";
            checkBoxUpperCase.Text = Languages.Translate(Languages.L.Uppercase) + " (26)";
            checkBoxDigits.Text = Languages.Translate(Languages.L.Digits) + " (10)";
            checkBoxSpecialChars.Text = Languages.Translate(Languages.L.Specials) + " (33)";
            #endregion
            hashSelector.DropDownStyle = ComboBoxStyle.DropDownList; //The user can only pick an algorithm, not type one
            hashSelector.SelectedIndex = 0;
            //Rainbow table: one of the two has to be selected, otherwise the input would be taken as a hash
            if (!radioButtonRegularRainbowTable.Checked && !radioButtonHashedRainbowTable.Checked) radioButtonRegularRainbowTable.Checked = true;
            //The Designer connects this handler to EnabledChanged (it fires when the UI is turned off/on), the right event is CheckedChanged
            radioButtonBruteForceHashed.EnabledChanged -= radioButton6_EnabledChanged;
            radioButtonBruteForceHashed.CheckedChanged -= radioButton6_EnabledChanged;
            radioButtonBruteForceHashed.CheckedChanged += radioButton6_EnabledChanged;
            //Timers: the handlers are added once, not at every click
            timerDictionary.Tick += UpdateUIPassword;
            timerRainbowTableGen.Tick += UpdateUIRainbowTable;
            timerRainbowTableAttack.Tick += (s, args) => UpdateTheUIRainbowTableAttack();
            timerBruteForce.Tick += UpdateTheUIBruteForceAttack;
            if (!FindIfTXTIsPresent("_wordlistInfo")) GenerateInfoTXT();
        }

        /// <summary>
        /// Checks if corresponding files exist for DictionaryAttack radioButtons
        /// </summary>
        private void RockYouRadioButtonsCheck()
        {
            radioButtonRockYouFull.Enabled = false;
            radioButtonRockYouShort.Enabled = false;
            radioButtonRockYouFullShortShort.Enabled = false;
            //radioButton04 (custom) is always available
            if (FindIfTXTIsPresent("rockyou")) radioButtonRockYouFull.Enabled = true;
            if (FindIfTXTIsPresent("rockyouShort")) radioButtonRockYouShort.Enabled = true;
            if (FindIfTXTIsPresent("rockyouVeryShort")) radioButtonRockYouFullShortShort.Enabled = true;
            //The user's choice stays (also a custom file), it is only changed when the chosen file does not exist
            if (radioButtonRockYouFull.Checked && radioButtonRockYouFull.Enabled) return;
            if (radioButtonRockYouShort.Checked && radioButtonRockYouShort.Enabled) return;
            if (radioButtonRockYouFullShortShort.Checked && radioButtonRockYouFullShortShort.Enabled) return;
            if (radioButtonRockyouCustom.Checked) return;
            //checked
            if (radioButtonRockYouFull.Enabled) radioButtonRockYouFull.Checked = true;
            else if (radioButtonRockYouShort.Enabled) radioButtonRockYouShort.Checked = true;
            else if (radioButtonRockYouFullShortShort.Enabled) radioButtonRockYouFullShortShort.Checked = true;
            else radioButtonRockyouCustom.Checked = true;
        }

        /// <summary>
        /// Checks if file with the name exists in the Wordlist path
        /// </summary>
        /// <param name="name">Name if the file</param>
        /// <returns></returns>
        private bool FindIfTXTIsPresent(string name)
        {
            return File.Exists(Path.Combine(Settings.DirectoryPathToWordlists, name + ".txt"));
        }

        /// <summary>
        /// Generates main info .txt
        /// </summary>
        private void GenerateInfoTXT()
        {
            string s = Languages.Translate(Languages.L.RockyouHasOver14MilPasswordsYouCanDownloadItFromHere) + ": " + "https://github.com/brannondorsey/naive-hashcat/releases/download/data/rockyou.txt \r\nRockYouShort 1mil.\r\nRockYouVeryShort 5k\r\n" + Languages.Translate(Languages.L.IfYouWantToAddMoreOrSomethingDifferentYouCanJustMakeSureTheFormatIsTheSame) + Languages.Translate(Languages.L.PleaseDontNameAnyFilesInThisDirectoryTempOrInputsplitTheyWillBeDeleted);
            string path = Path.Combine(Settings.DirectoryPathToWordlists, "_wordlistInfo.txt");
            try
            {
                File.WriteAllText(path, s);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not create _wordlistInfo.txt: " + ex.Message); //Only an info file, the form works without it
            }
        }

        /// <summary>
        /// Clears the log
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonLogClear_Click(object sender, EventArgs e)
        {
            listBoxLog.Items.Clear();
        }

        /// <summary>
        /// Save the log to .txt
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonLogSave_Click(object sender, EventArgs e)
        {
            FormManagement.SaveLog(listBoxLog, this);
        }
        #endregion

        #region Password Dictionary Attack

        DictionaryAttack dictionaryAttack = new DictionaryAttack();
        long passwordCheckLinesProcessedLastUpdate = 0;

        /// <summary>
        /// UI Update for Password based on timer 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateUIPassword(object sender, EventArgs e)
        {
            try
            {
                //time
                int passwordLinesProcessedBetweenUpdates = (int)(dictionaryAttack.CurrentLine - passwordCheckLinesProcessedLastUpdate);
                passwordCheckLinesProcessedLastUpdate = dictionaryAttack.CurrentLine;
                labelStatTimer.Text = Languages.Translate(Languages.L.Timer) + ": " + (dictionaryAttack.Stopwatch.ElapsedMilliseconds / 1000 + "." + dictionaryAttack.Stopwatch.ElapsedMilliseconds % 1000);
                //current speed
                double currentSpeed = passwordLinesProcessedBetweenUpdates / (Settings.UpdateUIms / 1000.0);
                labelStatCurrentSpeed.Text = Languages.Translate(Languages.L.CurrentSpeedS) + ": " + currentSpeed.ToString("#,0");
                //average speed
                double elapsedSeconds = dictionaryAttack.Stopwatch.ElapsedMilliseconds / 1000.0;
                double averageSpeed = elapsedSeconds > 0 ? dictionaryAttack.CurrentLine / elapsedSeconds : 0;
                if (!double.IsInfinity(averageSpeed)) labelStatSpeed.Text = Languages.Translate(Languages.L.AverageSpeedS) + ": " + Math.Floor(averageSpeed).ToString("#,0");
                else labelStatSpeed.Text = Languages.Translate(Languages.L.AverageSpeedS) + ": " + Languages.Translate(Languages.L.Yes);
                //attemps
                labelStatAttempts.Text = Languages.Translate(Languages.L.CurrentlyWorkingOnLine) + ": " + dictionaryAttack.CurrentLine.ToString("#,0");
                //progress
                progressBar1.Value = dictionaryAttack.Progress;
                //log (the worker writes into the list too, so it is copied and cleared under the same lock)
                List<string> newLogLines;
                lock (dictionaryAttack.LogOutput)
                {
                    newLogLines = new List<string>(dictionaryAttack.LogOutput);
                    dictionaryAttack.LogOutput.Clear();
                }
                if (Settings.ShowLog && newLogLines.Count > 0)
                {
                    foreach (string temp in newLogLines)
                    {
                        listBoxLog.Items.Add(temp);
                    }
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
            }
            catch (Exception ex)
            {
                if (!(ex is DivideByZeroException)) Console.WriteLine("UpdateUIPassword has an error: " + ex.Message); //Yeah it just tries to divide 0 on the start its okay its fine it can handle it
                return;
            }
        }

        /// <summary>
        /// Runs Dictionary Attack
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void buttonCheckPassword_Click(object sender, EventArgs e)
        {
            string pathToFile = "";
            string messageBoxAnswer = "";
            bool continueToChecker = true;
            //Empty lines are not passwords. A hash is compared without spaces around it
            string[] passwords = textBoxDictionary.Lines
                .Select(line => radioButtonRegularDictionary.Checked ? line : line.Trim())
                .Where(line => radioButtonRegularDictionary.Checked ? !string.IsNullOrEmpty(line) : !string.IsNullOrWhiteSpace(line))
                .ToArray();
            if (passwords.Length == 0)
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterValidValues), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            taskCurrentlyWorking = true;
            currentTaskType = TaskType.DictionaryAttack;
            TurnOffUI();
            //Decider of what txt to use
            if (radioButtonRockYouFull.Checked)
            {
                pathToFile = Path.Combine(Settings.DirectoryPathToWordlists, "rockyou.txt");
            }
            else if (radioButtonRockYouShort.Checked)
            {
                pathToFile = Path.Combine(Settings.DirectoryPathToWordlists, "rockyouShort.txt");
            }
            else if (radioButtonRockYouFullShortShort.Checked)
            {
                pathToFile = Path.Combine(Settings.DirectoryPathToWordlists, "rockyouVeryShort.txt");
            }
            else
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.InitialDirectory = Settings.DirectoryPathToWordlists;
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        pathToFile = openFileDialog.FileName; //Own txt
                        if (Settings.ShowLog)
                        {
                            listBoxLog.Items.Add(Languages.Translate(Languages.L.PathToWordlist) + ": " + pathToFile);
                            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                        }
                    }
                    else
                    {
                        if (Settings.ShowLog)
                        {
                            listBoxLog.Items.Add(Languages.Translate(Languages.L.NoPathSelectedCancellingProcess));
                            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                        }
                        continueToChecker = false;
                    }
                }
            }
            if (continueToChecker)
            {
                passwordCheckLinesProcessedLastUpdate = 0; //Counters of the previous run
                timerDictionary.Interval = Settings.UpdateUIms;
                timerDictionary.Start();
                if (radioButtonRegularDictionary.Checked)
                {
                    await Task.Run(() => { dictionaryAttack.MultiplePasswordFinder(pathToFile, passwords); });
                }
                else
                {
                    await Task.Run(() => { dictionaryAttack.MultiplePasswordBreaker(pathToFile, passwords, dictionaryAlgorithm); });
                }
                timerDictionary.Stop();
                UpdateUIPassword(sender, e);
                progressBar1.Value = 100;
                if (dictionaryAttack.UserAbandoned)
                {
                    ReportAbort();
                    taskCurrentlyWorking = false;
                    currentTaskType = TaskType.None;
                    TurnOnUI();
                    return; //cancels
                }
                //Console.WriteLine("passwordCheck.FoundMatch[i]: " + passwordCheck.FoundMatch.Count);
                //Console.WriteLine("passwords count " + passwords.Count)
                for (int i = 0; i < passwords.Count(); i++)
                {
                    if (dictionaryAttack.FoundMatch[i])
                    {
                        string temp = Languages.Translate(Languages.L.Password) + " " + dictionaryAttack.FoundPassword[i] + " " + Languages.Translate(Languages.L.HasBeenFoundInWordlistAtLine) + " " + dictionaryAttack.LineFoundMatch[i] + ". " + Languages.Translate(Languages.L.IRecommendUsingADifferentPassword) + Environment.NewLine;
                        messageBoxAnswer += temp;
                        if (Settings.ShowLog)
                        {
                            listBoxLog.Items.Add(temp);
                            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                        }
                    }
                    else
                    {
                        string temp = Languages.Translate(Languages.L.Password) + " '" + passwords[i] + "' " + Languages.Translate(Languages.L.HasNotBeenFoundInWordlistGoodJob) + Environment.NewLine;
                        messageBoxAnswer += temp;
                        if (Settings.ShowLog)
                        {
                            listBoxLog.Items.Add(temp);
                            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                        }
                    }
                }
                MessageBox.Show(messageBoxAnswer);
            }
            taskCurrentlyWorking = false;
            currentTaskType = TaskType.None;
            TurnOnUI();
        }

        /// <summary>
        /// what?
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBoxBruteForceInput_TextChanged(object sender, EventArgs e)
        {
            if (radioButtonRegularBruteForce.Checked)
            {
                numericUpDownLenght.Value = Math.Min(textBoxBruteForce.Text.Length, (int)numericUpDownLenght.Maximum); //A longer password would throw
                checkBoxUnknownLenghtBruteForce.Checked = false;
            }
            //Hashed: the length of the typed hash says nothing about the password, the length chosen by the user stays
        }

        /// <summary>
        /// Hashed brute force was selected (connected to CheckedChanged in Load): the length is unknown until the user sets one
        /// </summary>
        private void radioButton6_EnabledChanged(object sender, EventArgs e)
        {
            if (radioButtonBruteForceHashed.Checked)
            {
                checkBoxUnknownLenghtBruteForce.Checked = true;
                numericUpDownLenght.Value = 0;
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonRegularBruteForce.Checked)
            {
                checkBoxUnknownLenghtBruteForce.Checked = false;
                numericUpDownLenght.Value = Math.Min(textBoxBruteForce.Text.Length, (int)numericUpDownLenght.Maximum); //A longer password would throw
            }
        }

        /// <summary>
        /// Copies selected item from log to Clipboard
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxLog.SelectedItem != null) Clipboard.SetText(listBoxLog.SelectedItem.ToString());
                else MessageBox.Show(Languages.Translate(Languages.L.PleaseSelectAnItemFromTheLogListboxBeforeCopying), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(Languages.Translate(Languages.L.FailedToCopyToClipboard), Languages.Translate(Languages.L.ClipboardError), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Hash selector for rainbow algorithm
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hashSelectorRainbowTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            //algorithms were seperated before, now its one selector
            rainbowTableAlgorithm = (Hasher.HashingAlgorithm)hashSelector.SelectedIndex;
            bruteForceAlgorithm = (Hasher.HashingAlgorithm)hashSelector.SelectedIndex;
            dictionaryAlgorithm = (Hasher.HashingAlgorithm)hashSelector.SelectedIndex;
        }

        /// <summary>
        /// Deletes any temporary files
        /// </summary>
        /// <param name="fileNameToBeCleared"></param>
        private void FilesCleanUp(string fileNameToBeCleared)
        {
            string[] files = Directory.GetFiles(Settings.DirectoryPathToWordlists);
            foreach (string file in files)
            {
                if (Path.GetFileName(file) == fileNameToBeCleared)
                {
                    Debug.WriteLine("Temp file deleted: " + Path.GetFileName(file));
                    try
                    {
                        File.Delete(file);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("FilesCleanUp error: " + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Auto enabler for Unknow bruteLenght
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void numericUpDownLenght_ValueChanged(object sender, EventArgs e)
        {
            if (numericUpDownLenght.Value == 0)
            {
                checkBoxUnknownLenghtBruteForce.Enabled = true;
            }
            else
            {
                checkBoxUnknownLenghtBruteForce.Checked = false; //A chosen length means the length is known
                checkBoxUnknownLenghtBruteForce.Enabled = false;
            }
        }

        #endregion

        #region Password Strenght Calculator 

        /// <summary>
        /// Calculates the strenght of a password
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonCrackCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int numberOfChars = 0;
                if (checkBoxCrackLower.Checked) numberOfChars += 26;
                if (checkBoxCrackUpper.Checked) numberOfChars += 26;
                if (checkBoxCrackDigit.Checked) numberOfChars += 10;
                if (checkBoxCrackSpecial.Checked) numberOfChars += 33;

                if (numberOfChars == 0) //Nothing selected = nothing to count
                {
                    MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterValidValues), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int passwordLenght;
                if (!int.TryParse(textBoxCrackLenght.Text, out passwordLenght)) passwordLenght = textBoxCrackLenght.Text.Length;
                if (passwordLenght <= 0 || passwordLenght > PasswordStrenghtCalculator.MaxPasswordLenght) //The limit is the one from the message
                {
                    MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterANonzeroIntegerUpTo1000OrAPasswordInNumberOfCharactersPassword));
                    return;
                }
                BigInteger speed = 0;
                if (!BigInteger.TryParse(textBoxCrackSpeed.Text, out speed) || speed <= 0) //Zero or negative speed would divide by zero
                {
                    MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterANonzeroIntegerUpTo2BillionInNumberOfAttemptsS));
                    return;
                }

                BigInteger totalCombinations = PasswordStrenghtCalculator.Calculator(passwordLenght, numberOfChars, speed, out BigInteger timeInSec, out bool overflowed);
                //Output
                if (!overflowed)
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(PasswordStrenghtCalculator.Output(timeInSec));
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.NumberOfPossibleCombinations) + ": " + totalCombinations.ToString("N0"));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    MessageBox.Show(PasswordStrenghtCalculator.Output(timeInSec) + Environment.NewLine + Languages.Translate(Languages.L.NumberOfPossibleCombinations) + ": " + totalCombinations.ToString("N0"));
                }
                else
                {
                    //The calculator has already shown the error message, the log gets the same text
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.CountingErrorOccurredWeRecommendChoosingSmallerNumbers));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                }
            }
            catch (Exception ex)
            {
                string s = Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message;
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(s);
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                MessageBox.Show(s, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Rainbow Table

        RainbowTableGenerator rainbowTable = new RainbowTableGenerator();

        /// <summary>
        /// Main method for Rainbow table generator
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void buttonPreHash_Click(object sender, EventArgs e) //Dont Mind its called PreHash its Rainbow Table Generator
        {
            taskCurrentlyWorking = true;
            currentTaskType = TaskType.RainbowTableGenerator;
            TurnOffUI();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Settings.DirectoryPathToWordlists;
            //Timer (started only when the work starts)
            numberOfAttemptsInLastUpdateRainbowTable = 0;
            timerRainbowTableGen.Interval = Settings.UpdateUIms;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.InitialDirectory = Path.GetDirectoryName(openFileDialog.FileName);
                saveFileDialog.FileName = Path.GetFileNameWithoutExtension(openFileDialog.FileName) + "-" + rainbowTableAlgorithm.ToString() + ".txt";
                saveFileDialog.Filter = "Text files (*.txt)|*.txt"; // Only allow .txt files

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    timerRainbowTableGen.Start();
                    //MultiThread
                    if (checkBoxPerformanceMode.Checked && FormManagement.UseMultiThread())
                    {
                        int numberOfThreadsToUse = FormManagement.NumberOfThreadsToUse();
                        Console.WriteLine("Number of threads: " + numberOfThreadsToUse);
                        if (Settings.ShowLog)
                        {
                            listBoxLog.Items.Add(Languages.Translate(Languages.L.NumberOfThreadsUsed) + ": " + numberOfThreadsToUse);
                            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                        }
                        bool output = false;
                        await Task.Run(() =>
                        {
                            output = rainbowTable.GenerateRainbowTableMultiThread(numberOfThreadsToUse, openFileDialog.FileName, saveFileDialog.FileName, rainbowTableAlgorithm).Result;
                        });

                        if (output)
                        {
                            timerRainbowTableGen.Stop();
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add(rainbowTable.LogOutput);
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                            MessageBox.Show(Languages.Translate(Languages.L.RainbowTableHasBeenGeneratedSuccesfully));
                        }
                        else
                        {
                            timerRainbowTableGen.Stop();
                            if (userAbortedTheProcess) ReportAbort();
                            else
                            {
                                string s = Languages.Translate(Languages.L.ProgramCouldNotGenerateTheRainbowTableAbbandoningProcess);
                                if (Settings.ShowLog)
                                {
                                    listBoxLog.Items.Add(rainbowTable.LogOutput);
                                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                                }
                                MessageBox.Show(s);
                            }
                        }
                    }
                    //Single Thread
                    else
                    {
                        bool operationWasSuccesful = false;
                        await Task.Run(() =>
                        {
                            operationWasSuccesful = rainbowTable.GenerateRainbowTable(openFileDialog.FileName, saveFileDialog.FileName, rainbowTableAlgorithm);
                        });

                        if (operationWasSuccesful)
                        {
                            timerRainbowTableGen.Stop();
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add(rainbowTable.LogOutput);
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                            MessageBox.Show(Languages.Translate(Languages.L.RainbowTableHasBeenGeneratedSuccesfully));
                        }
                        else
                        {
                            timerRainbowTableGen.Stop();
                            if (userAbortedTheProcess) ReportAbort();
                            else
                            {
                                string s = Languages.Translate(Languages.L.ProgramCouldNotGenerateTheRainbowTableAbbandoningProcess);
                                if (Settings.ShowLog)
                                {
                                    listBoxLog.Items.Add(rainbowTable.LogOutput);
                                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                                }
                                MessageBox.Show(s);
                            }
                        }
                    }
                }
                else //The save dialog was cancelled, the same as cancelling the open dialog
                {
                    timerRainbowTableGen.Stop();
                    MessageBox.Show(Languages.Translate(Languages.L.RainbowTableGeneratorAbandoned));
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.RainbowTableGeneratorAbandoned));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                }
            }
            else
            {
                timerRainbowTableGen.Stop();
                MessageBox.Show(Languages.Translate(Languages.L.RainbowTableGeneratorAbandoned));
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(Languages.Translate(Languages.L.RainbowTableGeneratorAbandoned));
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
            }
            timerRainbowTableGen.Stop(); //Every way out of the method ends with a stopped timer
            TurnOnUI();
            FilesCleanUp("InputSplit");
            FilesCleanUp("Temp");
            taskCurrentlyWorking = false;
            currentTaskType = TaskType.None;
        }

        private long numberOfAttemptsInLastUpdateRainbowTable = 0;

        /// <summary>
        /// UI update for Rainbow Table
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateUIRainbowTable(object sender, EventArgs e)
        {
            try
            {
                if (rainbowTable.Stopwatch != null)
                {
                    if (rainbowTable.Stopwatch.ElapsedMilliseconds > 0 && rainbowTable.LinesProcessed > 0 && rainbowTable.AllLinesInInputFile > 0)
                    {
                        double speed = (rainbowTable.LinesProcessed - numberOfAttemptsInLastUpdateRainbowTable) / (Settings.UpdateUIms / 1000.0);
                        int progress = (int)((double)rainbowTable.LinesProcessed / rainbowTable.AllLinesInInputFile * 100);
                        numberOfAttemptsInLastUpdateRainbowTable = rainbowTable.LinesProcessed;
                        labelStatTimer.Text = Languages.Translate(Languages.L.Timer) + ": " + rainbowTable.Stopwatch.ElapsedMilliseconds / 1000 + "." + rainbowTable.Stopwatch.ElapsedMilliseconds % 1000;
                        double averageSpeed = Math.Floor(rainbowTable.LinesProcessed / (rainbowTable.Stopwatch.ElapsedMilliseconds / 1000.0));
                        labelStatSpeed.Text = Languages.Translate(Languages.L.AverageSpeedS) + ": " + averageSpeed.ToString("#,0");
                        labelStatCurrentSpeed.Text = Languages.Translate(Languages.L.CurrentSpeedS) + ": " + speed.ToString("#,0");
                        progressBar1.Value = Math.Min(100, progress);
                        //Refresh - The Labels dont update for some reason
                        labelStatTimer.Refresh();
                        labelStatSpeed.Refresh();
                        labelStatCurrentSpeed.Refresh();
                    }
                }
            }
            catch (DivideByZeroException) //it does that dont worry
            {
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR in UpdateUITable: " + ex.Message);
                return;
            }
        }

        #endregion

        #region Rainbow Table Attack  

        RainbowTableAttack rainbowTableAttack = new RainbowTableAttack();

        /// <summary>
        /// Rainbow Table main UI script
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void buttonRainbowTableAttack_Click(object sender, EventArgs e)
        {
            try
            {
                RainbowAttacknumberOfLinesInLastUpdate = 0; //Counter of the previous run
                timerRainbowTableAttack.Interval = Settings.UpdateUIms;
                TurnOffUI();
                taskCurrentlyWorking = true;
                currentTaskType = TaskType.RainbowTableAttack;
                string originalInput = textBoxRainbowTable.Text;
                if (radioButtonRegularRainbowTable.Checked) originalInput = hasher.Hash(originalInput, rainbowTableAlgorithm);
                else originalInput = originalInput.Trim().ToLowerInvariant(); //The hash is lowercase hex
                OpenFileDialog openFileDialog = new OpenFileDialog { InitialDirectory = Settings.DirectoryPathToWordlists };
                rainbowTableAttack.UseStopTimer = numericUpDownStopTimer.Value != 0;
                DialogResult dialogResult = openFileDialog.ShowDialog();
                if (dialogResult == DialogResult.OK)
                {
                    timerRainbowTableAttack.Start();
                    bool noErrorsFound = await rainbowTableAttack.PerformRainbowAttack(openFileDialog.FileName, originalInput, rainbowTableAlgorithm, (long)numericUpDownStopTimer.Value, (long)numericUpDownMaxAttempts.Value);
                    if (noErrorsFound)
                    {
                        if (Settings.ShowLog) listBoxLog.Items.Add("-----------------------------------------------");
                        if (rainbowTableAttack.FoundPasswordBool)
                        {
                            string foundPassword = rainbowTableAttack.FoundPassword;
                            string foundPasswordHash = hasher.Hash(foundPassword, rainbowTableAlgorithm);
                            long foundAtLine = rainbowTableAttack.FoundPasswordAtLine + 1;
                            string message = Languages.Translate(Languages.L.PasswordFoundWithRainbowTableAttack) + "\n" +
                                    Languages.Translate(Languages.L.OriginalPassword) + ": " + foundPassword + "\n" +
                                    Languages.Translate(Languages.L.OriginalPasswordHash) + ": " + originalInput + "\n" +
                                    Languages.Translate(Languages.L.FoundPasswordAtLine) + ": " + foundAtLine + "\n" +
                                    Languages.Translate(Languages.L.FoundPasswordHash) + ": " + foundPasswordHash + "\n" +
                                    Languages.Translate(Languages.L.FoundPasswordInUtf8) + ": " + foundPassword;
                            if (checkBoxHexOutputBruteForce.Checked) message += "\n" + Languages.Translate(Languages.L.FoundPasswordInHex) + ": " + ConvertToHexBasedOnUser(foundPassword);
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.PasswordFoundWithRainbowTableAttack));
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.OriginalPassword) + ": " + foundPassword);
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.FoundPasswordHash) + ": " + originalInput);
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.FoundPasswordAtLine) + ": " + foundAtLine);
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.FoundPasswordInUtf8) + ": " + foundPassword);
                                if (checkBoxHexOutputBruteForce.Checked) listBoxLog.Items.Add(Languages.Translate(Languages.L.FoundPasswordInHex) + ": " + ConvertToHexBasedOnUser(foundPassword));
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                            if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop();
                            PasswordFoundMessageBox(message, originalInput, foundPassword, rainbowTableAlgorithm);
                        }
                        //abort
                        else if (userAbortedTheProcess || rainbowTableAttack.CancelTokenActive())
                        {
                            ReportAbort();
                            if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop();
                        }
                        //ran out of time
                        else if (rainbowTableAttack.RanOutOfTime)
                        {
                            MessageBox.Show(Languages.Translate(Languages.L.TheProgramCouldNotFindThePasswordWithinTheTimeLimit), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.TheProgramCouldNotFindThePasswordWithinTheTimeLimit));
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                            if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop();
                        }
                        //ran out of attempts
                        else if (rainbowTableAttack.RanOutOfAttempts)
                        {
                            MessageBox.Show(Languages.Translate(Languages.L.TheProgramCouldNotFindThePasswordWithinTheAttemptLimit), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.TheProgramCouldNotFindThePasswordWithinTheAttemptLimit));
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                            if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop();
                        }
                        //didnt find
                        else
                        {
                            MessageBox.Show(Languages.Translate(Languages.L.CouldNotFindPasswordInTheFile), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.CouldNotFindPasswordInTheFile));
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                            if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop();
                        }
                    }
                    //failed (an aborted attack also ends here)
                    else
                    {
                        if (userAbortedTheProcess) ReportAbort();
                        else
                        {
                            string failedText = Languages.TranslateOrDefault("CouldNotRunTheRainbowTableAttack", "Could not run the Rainbow Table Attack (wrong file or algorithm).");
                            MessageBox.Show(failedText, Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add(failedText);
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                        }
                        if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop();
                    }
                }
                else if (dialogResult == DialogResult.Cancel || dialogResult == DialogResult.Abort)
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.RainbowTableAttackAbbandoned));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop();
                    MessageBox.Show(Languages.Translate(Languages.L.RainbowTableAttackAbbandoned), Languages.Translate(Languages.L.Cancel), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.TranslateOrDefault("InvalidFileFormatOrFileNotFoundCancellingRainbowTableAttack", "Invalid file format or file not found, cancelling the Rainbow Table Attack."));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop();
                }
                if (timerRainbowTableAttack != null) timerRainbowTableAttack.Stop(); //The timer is used again by the next attack, it is not disposed
                TurnOnUI();
                taskCurrentlyWorking = false;
                currentTaskType = TaskType.None;
            }
            catch (Exception ex)
            {
                timerRainbowTableAttack.Stop();
                MessageBox.Show(Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                TurnOnUI();
                FilesCleanUp("InputSplit");
                FilesCleanUp("Temp");
                taskCurrentlyWorking = false;
                currentTaskType = TaskType.None;
            }
        }

        long RainbowAttacknumberOfLinesInLastUpdate = 0;

        /// <summary>
        /// UI Update for Rainbow Table
        /// </summary>
        private void UpdateTheUIRainbowTableAttack()
        {
            try
            {
                if (rainbowTableAttack.Stopwatch != null)
                {
                    long currentLinesProcessed = rainbowTableAttack.LinesProcessed;
                    int triesBetween = (int)(currentLinesProcessed - RainbowAttacknumberOfLinesInLastUpdate);
                    RainbowAttacknumberOfLinesInLastUpdate = currentLinesProcessed;

                    //Timer
                    labelStatTimer.Text = Languages.Translate(Languages.L.Timer) + ": " + rainbowTableAttack.Stopwatch.ElapsedMilliseconds / 1000 + "." + rainbowTableAttack.Stopwatch.ElapsedMilliseconds % 1000;

                    // Speed Calculation
                    double speed = triesBetween / (Settings.UpdateUIms / 1000.0);
                    labelStatCurrentSpeed.Text = Languages.Translate(Languages.L.CurrentSpeedS) + ": " + speed.ToString("#,0");
                    labelStatAttempts.Text = Languages.Translate(Languages.L.NumberOfLinesProcessed) + ": " + currentLinesProcessed.ToString("#,0");

                    // Average Speed Calculation
                    double averageSpeed = 0;
                    if (rainbowTableAttack.Stopwatch.ElapsedMilliseconds != 0) averageSpeed = currentLinesProcessed / (rainbowTableAttack.Stopwatch.ElapsedMilliseconds / 1000.0);
                    labelStatSpeed.Text = Languages.Translate(Languages.L.AverageSpeedS) + ": " + Math.Floor(averageSpeed).ToString("#,0");

                    // Progress Bar Update
                    int progress = 0;
                    if (rainbowTableAttack.TotalLinesInFile != 0) progress = (int)((double)currentLinesProcessed / rainbowTableAttack.TotalLinesInFile * 100);
                    progressBar1.Value = Math.Max(0, Math.Min(progress, 100)); //<0-100>

                    // Log
                    if (rainbowTableAttack.LogOutput != null && Settings.ShowLog)
                    {
                        List<string> logs = rainbowTableAttack.LogOutput.ToList(); //avoid reading LogOutput while its being changed
                        rainbowTableAttack.LogReset(); // Clear logs after adding them
                        foreach (string logEntry in logs) listBoxLog.Items.Add(logEntry);
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                }
            }
            catch (DivideByZeroException) //it does that dont worry
            {
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR in UpdateUI Rainbow Table Attack: " + ex.Message);
                return;
            }
        }

        #endregion

        #region Password BruteForce Attack

        BruteForceAttack bruteForce = new BruteForceAttack();

        /// <summary>
        /// Main UI BruteForce method 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void buttonBruteForceAttack_Click(object sender, EventArgs e)
        {
            //Checks before anything is turned off
            if (!checkBoxLowerCase.Checked && !checkBoxUpperCase.Checked && !checkBoxDigits.Checked && !checkBoxSpecialChars.Checked)
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterValidValues), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning); //No characters to try
                return;
            }
            if (textBoxBruteForce.Text.Length == 0 || (radioButtonBruteForceHashed.Checked && string.IsNullOrWhiteSpace(textBoxBruteForce.Text)))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterValidValues), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning); //Nothing to look for
                return;
            }
            taskCurrentlyWorking = true;
            currentTaskType = TaskType.BruteForceAttack;
            TurnOffUI();
            try
            {
                string userHashInput = textBoxBruteForce.Text;
                int userPasswordLenght = 0;
                if (radioButtonRegularBruteForce.Checked)
                {
                    userPasswordLenght = textBoxBruteForce.Text.Length;
                    userHashInput = hasher.Hash(textBoxBruteForce.Text, bruteForceAlgorithm);
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.Hashing) + " '" + textBoxBruteForce.Text + "' " + Languages.Translate(Languages.L.Into) + " " + userHashInput + ".");
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                }
                else
                {
                    userHashInput = textBoxBruteForce.Text.Trim().ToLowerInvariant(); //The hash is lowercase hex, without spaces
                    userPasswordLenght = (int)numericUpDownLenght.Value;
                }
                if (checkBoxUnknownLenghtBruteForce.Checked) userPasswordLenght = 0;

                //SetUp
                //AllUsableChars Based on Input
                BruteForceAttack.usableChars = bruteForce.SelectAllUsableChars(
                     checkBoxLowerCase.Checked,
                     checkBoxUpperCase.Checked,
                     checkBoxDigits.Checked,
                     checkBoxSpecialChars.Checked
                 );
                //timer (the Tick handler is added once in Load)
                numberOfAttemptsInLastUpdateBruteForce = 0; //Counter of the previous run
                timerBruteForce.Interval = Settings.UpdateUIms;

                //Task Set Up
                BigInteger temp = bruteForce.CalculateAllPossibleCombinations(checkBoxUnknownLenghtBruteForce.Checked, userPasswordLenght);
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(Languages.Translate(Languages.L.NumberOfAllPossibleCombinations) + ": " + temp.ToString("N0"));
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                //multi thread
                if (checkBoxPerformanceMode.Checked && FormManagement.UseMultiThread())
                {
                    Console.WriteLine(Languages.Translate(Languages.L.PerformanceModeOn));
                    timerBruteForce.Start();
                    await Task.Run(() => bruteForce.BruteForceAttackMultiThread(
                        bruteForceAlgorithm, //algorithm
                        userHashInput, //input
                        (ulong)numericUpDownMaxAttempts.Value, //maxAttempts
                        userPasswordLenght, //password lenght (0 if more)
                        checkBoxUnknownLenghtBruteForce.Checked,
                        (ulong)numericUpDownStopTimer.Value)); //Time to stop in sec.
                }
                //single Thread
                else
                {
                    Console.WriteLine(Languages.Translate(Languages.L.PerformanceModeOff));
                    timerBruteForce.Start();
                    await Task.Run(() => bruteForce.PasswordBruteForce
                    (
                        bruteForceAlgorithm, //algorithm
                        false, //useMultiThreading
                        0, //ThreadID
                        1, //numberOfThreadsUsed
                        userHashInput,
                        (ulong)numericUpDownMaxAttempts.Value,
                        userPasswordLenght,
                        (ulong)numericUpDownStopTimer.Value,
                        //next is completely useless for single thread
                        0, //start Index
                        temp)); //end Index
                }
                timerBruteForce.Stop();
                UpdateTheUIBruteForceAttack(sender, e); //last update
                //Output
                string elapsedText = FormatElapsed(bruteForce.Stopwatch) + " s";
                long elapsedMilliseconds = bruteForce.Stopwatch.ElapsedMilliseconds;
                double averageSpeedValue = elapsedMilliseconds > 0 ? bruteForce.Attempts / (elapsedMilliseconds / 1000.0) : 0;
                string averageSpeedText = Math.Floor(averageSpeedValue).ToString("#,0") + " /s";
                if (bruteForce.FoundPasswordBool)
                {
                    string foundPasswordHash = hasher.Hash(bruteForce.FoundPassword, bruteForceAlgorithm);
                    string message = Languages.Translate(Languages.L.PasswordFound) + "\n" +
                              "\n" + Languages.Translate(Languages.L.OriginalHash) + ": " + userHashInput +
                              "\n" + Languages.Translate(Languages.L.FoundPasswordHash) + ": " + foundPasswordHash +
                              "\n" + Languages.Translate(Languages.L.FoundPasswordInUtf8) + ": " + bruteForce.FoundPassword;
                    if (checkBoxHexOutputBruteForce.Checked) message += "\n" + Languages.Translate(Languages.L.FoundPasswordInHex) + ": " + ConvertToHexBasedOnUser(bruteForce.FoundPassword);
                    message += "\n" + Languages.Translate(Languages.L.Attempts) + ": " + bruteForce.Attempts +
                              "\n" + Languages.Translate(Languages.L.Timer) + ": " + elapsedText +
                              "\n" + Languages.Translate(Languages.L.AverageSpeed) + ": " + averageSpeedText;

                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add("----------------------------");
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.PasswordFound));
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.OriginalHash) + ": " + userHashInput);
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.FoundPasswordHash) + ": " + foundPasswordHash);
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.FoundPasswordInUtf8) + ": " + bruteForce.FoundPassword);
                        if (checkBoxHexOutputBruteForce.Checked) listBoxLog.Items.Add(Languages.Translate(Languages.L.FoundPasswordInHex) + ": " + ConvertToHexBasedOnUser(bruteForce.FoundPassword));
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.Attempts) + ": " + bruteForce.Attempts);
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.Timer) + ": " + elapsedText);
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.AverageSpeed) + ": " + averageSpeedText);
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    PasswordFoundMessageBox(message, userHashInput, bruteForce.FoundPassword, bruteForceAlgorithm);
                }
                else if (bruteForce.RanOutOfAttemps)
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.CouldNotFindAPasswordUnderTheGivenAttempts));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    MessageBox.Show(Languages.Translate(Languages.L.CouldNotFindAPasswordUnderTheGivenAttempts), Languages.Translate(Languages.L.Abandoned), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (bruteForce.RanOutOfTime)
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.TheProgramCouldNotFindThePasswordWithinTheTimeLimit));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    MessageBox.Show(Languages.Translate(Languages.L.TheProgramCouldNotFindThePasswordWithinTheTimeLimit), Languages.Translate(Languages.L.Abandoned), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (bruteForce.UserAborted || userAbortedTheProcess)
                {
                    ReportAbort();
                }
                else
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.CouldNotFindTheOriginalPassword));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    MessageBox.Show(Languages.Translate(Languages.L.CouldNotFindTheOriginalPassword));
                }
            }
            catch (Exception ex)
            {
                timerBruteForce.Stop();
                MessageBox.Show(Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                taskCurrentlyWorking = false; //Nothing is running anymore (Abort would show an error otherwise)
                currentTaskType = TaskType.None;
                TurnOnUI();
            }
        }
        private long numberOfAttemptsInLastUpdateBruteForce = 0;


        /// <summary>
        /// UI update for BruteForceAttack based on a timer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateTheUIBruteForceAttack(object sender, EventArgs e)
        {
            try
            {
                if (bruteForce.Stopwatch != null) //Also the very first milliseconds, a fast find would show no time otherwise
                {
                    long elapsedMilliseconds = bruteForce.Stopwatch.ElapsedMilliseconds;
                    labelStatTimer.Text = Languages.Translate(Languages.L.Timer) + ": " + FormatElapsed(bruteForce.Stopwatch) + " s";
                    int triesBetween = (int)(bruteForce.Attempts - numberOfAttemptsInLastUpdateBruteForce);
                    numberOfAttemptsInLastUpdateBruteForce = bruteForce.Attempts;

                    //Update Speed
                    double speed = triesBetween / (Settings.UpdateUIms / 1000.0);
                    labelStatCurrentSpeed.Text = Languages.Translate(Languages.L.CurrentSpeedS) + ": " + speed.ToString("#,0");

                    //Attempts
                    labelStatAttempts.Text = Languages.Translate(Languages.L.NumberOfAttempts) + ": " + bruteForce.Attempts.ToString("#,0");

                    //Update Average Speed
                    double averageSpeed = 0;
                    if (elapsedMilliseconds > 0) averageSpeed = bruteForce.Attempts / (elapsedMilliseconds / 1000.0); //Average speed per second
                    labelStatSpeed.Text = Languages.Translate(Languages.L.AverageSpeedS) + ": " + Math.Floor(averageSpeed).ToString("#,0");

                    //update progressbar
                    progressBar1.Value = bruteForce.Progress;
                }
            }
            catch (DivideByZeroException) //it does that dont worry
            {
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR in UpdateUITable brute force attack: " + ex.Message);
                return;
            }
        }

        /// <summary>
        /// Elapsed time of a stopwatch as seconds.milliseconds (5 ms is 0.005, not 0.5)
        /// </summary>
        private static string FormatElapsed(Stopwatch stopwatch)
        {
            long milliseconds = stopwatch == null ? 0 : stopwatch.ElapsedMilliseconds;
            return (milliseconds / 1000) + "." + (milliseconds % 1000).ToString("000");
        }
        #endregion

        /// <summary>
        /// Turns off every UI element except the labels
        /// </summary>
        private void TurnOffUI()
        {
            progressBar1.Value = 0;
            TurnOffUIRecursive(this);
        }


        /// <summary>
        /// Turns off UI recursively :)
        /// </summary>
        /// <param name="c"></param>
        private void TurnOffUIRecursive(Control c)
        {
            if (c == buttonCancel) //dont turn off the cancel button
            {
                return;
            }
            if ((c is Label)) return; //Labels dont have children (just like you)
            if (c is GroupBox || c is TableLayoutPanel || c is Form) //dont turn off the box itself
            {
                foreach (Control child in c.Controls)
                {
                    TurnOffUIRecursive(child);
                }
                return;
            }
            c.Enabled = false;
            foreach (Control child in c.Controls)
            {
                TurnOffUIRecursive(child);
            }
        }


        /// <summary>
        /// Turns on every UI element
        /// </summary>
        private void TurnOnUI()
        {
            progressBar1.Value = 0;
            userAbortedTheProcess = false; //yes I reset it here shut
            TurnOnUIRecursive(this); //Needs to be before RockYouRadioButtonsCheck
            RockYouRadioButtonsCheck();
        }

        /// <summary>
        /// Turns on UI recursively
        /// </summary>
        /// <param name="c"></param>
        private void TurnOnUIRecursive(Control c)
        {
            c.Enabled = true;
            foreach (Control child in c.Controls)
            {
                TurnOnUIRecursive(child);
            }
        }


        /// <summary>
        /// Convers Hex based on user Settings
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private string ConvertToHexBasedOnUser(string text) //The callers show the HEX line only when the user wants it
        {
            return FormManagement.ConvertStringToHex(text);
        }

        /// <summary>
        /// Says that the user aborted the process (the one place for it, called when the aborted task ends)
        /// </summary>
        private void ReportAbort()
        {
            if (Settings.ShowLog)
            {
                listBoxLog.Items.Add(Languages.Translate(Languages.L.TheUserHasAbortedTheProcess));
                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            }
            MessageBox.Show(Languages.Translate(Languages.L.TheProcessHasBeenAbandoned), Languages.Translate(Languages.L.Aborted), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        /// <summary>
        /// Shows a message box
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inputHash"></param>
        /// <param name="password"></param>
        /// <param name="algorithm">Algorithm of the attack that found the password</param>
        public void PasswordFoundMessageBox(string message, string inputHash, string password, Hasher.HashingAlgorithm algorithm)
        {
            if (MessageBox.Show(Languages.Translate(Languages.L.WouldYouLikeToSaveFoundPasswordToATxtFile), Languages.Translate(Languages.L.Confirmation), MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                try
                {
                    string folder = Path.GetFullPath(Settings.DirectoryPathToWordlists);
                    //Finding name (the same name that is written is the one that is checked)
                    int number = 1;
                    string fullPath = Path.Combine(folder, "JailbreakPassword (" + algorithm.ToString() + ")-" + number + ".txt");
                    while (File.Exists(fullPath))
                    {
                        number++;
                        fullPath = Path.Combine(folder, "JailbreakPassword (" + algorithm.ToString() + ")-" + number + ".txt");
                    }
                    //Writing Results
                    using (StreamWriter writer = new StreamWriter(fullPath))
                    {
                        writer.WriteLine("Algorithm=" + algorithm.ToString());
                        writer.WriteLine("<HASH>");
                        writer.WriteLine("Input hash: " + inputHash);
                        writer.WriteLine("Found hash: " + hasher.Hash(password, algorithm));
                        writer.WriteLine("Password UTF-8: " + password);
                        if (checkBoxHexOutputBruteForce.Checked) writer.WriteLine("Password HEX:  " + ConvertToHexBasedOnUser(password));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            MessageBox.Show(message, Languages.Translate(Languages.L.PasswordFound), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Cancels the current task using Tokens. The message about the abort is shown once, when the aborted task ends
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonCancel_Click(object sender, EventArgs e) //Abort
        {
            if (taskCurrentlyWorking)
            {
                userAbortedTheProcess = true;
                switch (currentTaskType)
                {
                    case TaskType.RainbowTableGenerator:
                        {
                            rainbowTable.Abort(); //The timers are not disposed, they are used again by the next run
                            break;
                        }
                    case TaskType.RainbowTableAttack:
                        {
                            rainbowTableAttack.Abort();
                            break;
                        }
                    case TaskType.DictionaryAttack:
                        {
                            dictionaryAttack.Abort();
                            break;
                        }
                    case TaskType.BruteForceAttack:
                        {
                            bruteForce.Abort();
                            break;
                        }
                    case TaskType.None:
                        {
                            MessageBox.Show(Languages.Translate(Languages.L.ErrorCouldNotStopTheProcess), Languages.Translate(Languages.L.Aborted), MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                        }
                }
            }
        }

        private void radioButtonHashedDictionary_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
