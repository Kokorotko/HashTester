/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Main UI Form
 *@file: Form1.cs
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Forms;
using static HashTester.Hasher;
using static HashTester.Settings;
using static HashTester.StripMenu;

namespace HashTester
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        Hasher.HashingAlgorithm algorithm;
        Hasher hasher = new Hasher();
        readonly string programVersion = "2.1.0";
        private bool updateAvailable = false;
        FontScaling scaling;

        #region Form Stuff Handling

        /// <summary>
        /// Grabs text from textbox and hashes it based on algorithm and salt/pepper settings
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonHashSimpleText_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(textHashSimple.Text)) //check
            {
                bool askForSaltPepper = false;
                if (Settings.UsePepper || Settings.UseSalt)
                {
                    askForSaltPepper = true;
                }
                ProcessingHash(textHashSimple.Lines, algorithm, askForSaltPepper);
            }
        }

        /// <summary>
        /// Hashes from .txt file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void TXTInput_Click(object sender, EventArgs e)
        {
            bool askForSaltPepper = false;
            if (Settings.UsePepper || Settings.UseSalt)
            {
                askForSaltPepper = true;
            }
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Settings.DirectoryExeBase;
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            openFileDialog.DefaultExt = "txt";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                ProcessingHashTXTInput(algorithm, openFileDialog.FileName ,askForSaltPepper);
            }
            else
            {
                MessageBox.Show(Languages.Translate(Languages.L.InputCancelled), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Clears listbox (wow)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonClearListBox_Click(object sender, EventArgs e)
        {
            listBoxLog.Items.Clear();
            //UpdateMenuStripSettings();
        }

        /// <summary>
        /// Changes selected algorithm based on comboBox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hashSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            algorithm = (Hasher.HashingAlgorithm)hashSelector.SelectedIndex;
        }

        #endregion

        #region ProcessingHash


        /// <summary>
        /// Creates hash (or multiple hashes) and returns it based on options
        /// </summary>
        /// <param name="originalText"></param>
        /// <param name="algorithm"></param>
        /// <param name="askForSaltPepper"></param>
        public void ProcessingHash(string[] originalText, Hasher.HashingAlgorithm algorithm, bool askForSaltPepper)
        {
            bool usingSaltAndPepper = false;
            bool isSaltUsed = false;
            bool isPepperUsed = false;
            string salt = "";
            string pepper = "";
            OutputHandler outputHandler = new OutputHandler(algorithm);
            string[] outputString = new string [originalText.Length];
            if (askForSaltPepper) usingSaltAndPepper = hasher.IsUsingSaltAndPepper(out isSaltUsed, out isPepperUsed, out salt, out pepper);
            if (!usingSaltAndPepper && hasher.LastSaltPepperDialogCancelled) return; //The user cancelled the dialog ==> the whole action is cancelled
            for (int i = 0; i < originalText.Length; i++)
            {
                string hash = string.Empty;
                if (usingSaltAndPepper)
                {
                    //Console.WriteLine("ProcessHashing - Salt: " + salt);
                    //Console.WriteLine("ProcessHashing - Pepper: " + pepper);
                    hash = hasher.HashSaltPepper(originalText[i], isSaltUsed, isPepperUsed, salt, pepper, algorithm);
                }
                else
                {
                    hash = hasher.Hash(originalText[i], algorithm);
                }
                outputString[i] = outputHandler.OutputStyleString(originalText[i], hash, i + 1, isSaltUsed, isPepperUsed, salt, pepper);                
            }
            outputHandler.OutputTypeShow(outputString, listBoxLog);
        }


        /// <summary>
        /// Creates hashes from a .txt file and returns it based on options
        /// </summary>
        /// <param name="algorithm">Hash algorithm</param>
        /// <param name="fileNamePath">File path to file</param>
        /// <param name="askForSaltPepper">True if you want to use salt and or pepper</param>
        public void ProcessingHashTXTInput(Hasher.HashingAlgorithm algorithm, string fileNamePath, bool askForSaltPepper)
        {
            using (StreamReader reader = new StreamReader(fileNamePath))
            {
                List<string> lines = new List<string>();
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (!string.IsNullOrEmpty(line)) lines.Add(line); //Empty lines are not hashed
                }
                ProcessingHash(lines.ToArray(), algorithm, askForSaltPepper);
            }
         }
        

        /// <summary>
        /// Creates hash (or multiple) and outputs it into a listbox
        /// </summary>
        /// <param name="originalText"></param>
        /// <param name="algorithm"></param>
        /// <param name="listbox"></param>
        public static void ProcessingHash(string[] originalText, Hasher.HashingAlgorithm[] algorithm, ListBox listbox)
        {
            Hasher hasher = new Hasher(); //Static, so MultipleHashing does not need a whole Form1 instance
            bool usingSaltAndPepper = hasher.IsUsingSaltAndPepper(out bool isSaltUsed, out bool isPepperUsed, out string salt, out string pepper);
            if (!usingSaltAndPepper && hasher.LastSaltPepperDialogCancelled) return; //The user cancelled the dialog ==> the whole action is cancelled
            List<string> outputString = new List<string>();
            OutputHandler outputHandler;
            for (int i = 0; i < originalText.Length; i++)
            {
                foreach (Hasher.HashingAlgorithm currentlyUsedAlgorithm in algorithm)
                {
                    string hash;
                    if (usingSaltAndPepper)
                    {
                        Console.WriteLine("ProcessHashing - Salt: " + salt);
                        Console.WriteLine("ProcessHashing - Pepper: " + pepper);
                        hash = hasher.HashSaltPepper(originalText[i], isSaltUsed, isPepperUsed, salt, pepper, currentlyUsedAlgorithm);
                    }
                    else
                    {
                        hash = hasher.Hash(originalText[i], currentlyUsedAlgorithm);
                    }
                    outputHandler = new OutputHandler(currentlyUsedAlgorithm);
                    outputString.Add(outputHandler.OutputStyleString(originalText[i], hash, i + 1, isSaltUsed, isPepperUsed, salt, pepper));
                }
            }
            outputHandler = new OutputHandler();
            outputHandler.OutputTypeShow(outputString.ToArray(), listbox);
        }


        /// <summary>
        /// Creates hash (or hashes) from .txt file and outputs into a listbox
        /// </summary>
        /// <param name="algorithm"></param>
        /// <param name="listbox">Listbox for output</param>
        public static void ProcessingHashTXTInput(Hasher.HashingAlgorithm[] algorithm, ListBox listbox)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Settings.DirectoryExeBase;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamReader reader = new StreamReader(openFileDialog.FileName))
                {
                    List<string> text = new List<string>();
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (!string.IsNullOrEmpty(line)) text.Add(line); //Empty lines are not hashed
                    }
                    ProcessingHash(text.ToArray(), algorithm, listbox);
                }
            }
            else
            {
                MessageBox.Show(Languages.Translate(Languages.L.InputCancelled), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region SaltAndPepperLogic


        /// <summary>
        /// Between step if you want to add salt or pepper
        /// </summary>
        /// <param name="text">Original input you want to add salt and or pepper to</param>
        /// <param name="isSaltUsed">True if you want to use salt</param>
        /// <param name="isPepperUsed">True if you want to use pepper</param>
        /// <param name="salt">Is empty if isSaltUsed is false</param>
        /// <param name="pepper">Is empty if isPepper used is false</param>
        /// <param name="hashID">Outputs hashID for future clarification</param>
        /// <returns></returns>
        public bool IsUsingSaltAndPepper(string text, out bool isSaltUsed, out bool isPepperUsed, out string salt, out string pepper, out string hashID)
        {
            hashID = "";
            salt = "";
            pepper = "";
            isSaltUsed = false;
            isPepperUsed = false;
            if (Settings.UseSalt || Settings.UsePepper)
            {
                DialogResult var = FormManagement.SpawnForm(FormManagement.Forms.SaltAndPepperSetup, true);
                if (var == DialogResult.OK)
                {
                    FormManagement.Form_SaltAndPepperSetup.GetSaltPepperInformation
                        (
                        out bool generateSalt,
                        out int saltLength,
                        out string ownSalt,
                        out bool generatePepper,
                        out int pepperLength,
                        out string ownPepper,
                        out hashID
                        );
                    if (generateSalt || generatePepper)
                    {
                        salt = generateSalt ? hasher.GenerateSalt(saltLength) : ownSalt;
                        pepper = generatePepper ? hasher.GeneratePepper(pepperLength) : ownPepper;

                        if (generateSalt)
                        {
                            hasher.SaveSalt(hashID, salt, pepper.Length);
                        }
                        isSaltUsed = generateSalt;
                        isPepperUsed = generatePepper;
                    }
                    else
                    {
                        isSaltUsed = Settings.UseSalt;
                        isPepperUsed = Settings.UsePepper;
                        salt = ownSalt;
                        pepper = ownPepper;
                        if (ownSalt != "")
                        {
                            hasher.SaveSalt(hashID, salt, pepper.Length);
                        }
                    }
                }
                else return false;
            }
            return true;
        }
        #endregion

        #region Languages Setup

        /// <summary>
        /// Sets up all text based on selected languages for Form1
        /// </summary>
        private void FormUISetUpLanguages()
        {
            labelCreditsMadeBy.Text = Languages.Translate(Languages.L.ProgramMadeBy);
            labelCreator.Text = "Kamil Franek";
            labelCurrentVersion.Text = Languages.Translate(Languages.L.CurrentVersion);
            labelVersion.Text = programVersion;
            if (updateAvailable) labelCreditsMadeBy.Text += Environment.NewLine + Languages.Translate(Languages.L.ANewVersionOfTheApplicationIsAvailable);
            //Form
            buttonHashSimpleText.Text = Languages.Translate(Languages.L.HashText);
            buttonFileInput.Text = Languages.Translate(Languages.L.HashAFile);
            buttonClearListBox.Text = Languages.Translate(Languages.L.ClearListbox);
            buttonSaveLog.Text = Languages.Translate(Languages.L.SaveLog);
            buttonClipboard.Text = Languages.Translate(Languages.L.Clipboard);
        }


        #endregion

        #region Clipboard

        /// <summary>
        /// Copies text from selected item in Log to a Clipboard
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBoxLog.SelectedItem != null) Clipboard.SetText(listBoxLog.SelectedItem.ToString());
                else MessageBox.Show(Languages.Translate(Languages.L.PleaseSelectAnItemFromTheListBeforeCopying), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show(Languages.Translate(Languages.L.FailedToCopyToClipboard), Languages.Translate(Languages.L.ClipboardError), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        /// <summary>
        /// Checks for updates (works with GithubAPI)
        /// </summary>
        /// <returns></returns>
        /// 
        public async Task CheckForUpdates()
        {
            if (!NetworkInterface.GetIsNetworkAvailable()) return; //Dont check for updates when there is no internet...stupid
            if (!GithubAPI.CheckGithubAPITime()) return; //Please dont spam the Github API :( - 24 hours delay
            try
            {
                GithubAPI githubAPI = new GithubAPI();
                string githubVersionString = await githubAPI.GetVersion();
                if (string.IsNullOrWhiteSpace(githubVersionString)) return; //Unreadable tag ==> silently skip
                Settings.GithubRequestAPI = DateTime.Now;
                Version githubVersionL = new Version(githubVersionString);
                Version currentVersion = new Version(programVersion);
                if (githubVersionL > currentVersion) //Big Update
                {
                    if (githubVersionL.Major > currentVersion.Major)
                    {
                        if (Settings.RemindUpdate) MessageBox.Show(Languages.Translate(Languages.L.AMajorUpdateIsAvailableAtHttpsgithubcomkokorotkohashtesterreleases) + "\n" + Languages.Translate(Languages.L.NewVersion) + ": " + githubVersionString + "\n" + Languages.Translate(Languages.L.CurrentVersion) + ": " + programVersion, Languages.Translate(Languages.L.ANewVersionOfTheApplicationIsAvailableAtHttpsgithubcomkokorotkohashtesterreleases), MessageBoxButtons.OK, MessageBoxIcon.Information); //Nothing to cancel
                        updateAvailable = true;
                    }
                    else if (githubVersionL.Minor > currentVersion.Minor) //medium Update
                    {
                        if (Settings.RemindUpdate) MessageBox.Show(Languages.Translate(Languages.L.ANewVersionOfTheApplicationIsAvailableAtHttpsgithubcomkokorotkohashtesterreleases) + "\n" + Languages.Translate(Languages.L.NewVersion) + ": " + githubVersionString + "\n" + Languages.Translate(Languages.L.CurrentVersion) + ": " + programVersion, Languages.Translate(Languages.L.ANewVersionOfTheApplicationIsAvailableAtHttpsgithubcomkokorotkohashtesterreleases), MessageBoxButtons.OK, MessageBoxIcon.Information); //Nothing to cancel
                        updateAvailable = true;
                    }
                    else //Small Update
                    {
                        if (Settings.RemindUpdate) MessageBox.Show(Languages.Translate(Languages.L.AMinorUpdateIsAvailableAtHttpsgithubcomkokorotkohashtesterreleases) + "\n" + Languages.Translate(Languages.L.NewVersion) + ": " + githubVersionString + "\n" + Languages.Translate(Languages.L.CurrentVersion) + ": " + programVersion, Languages.Translate(Languages.L.ANewVersionOfTheApplicationIsAvailableAtHttpsgithubcomkokorotkohashtesterreleases), MessageBoxButtons.OK, MessageBoxIcon.Information); //Nothing to cancel
                        updateAvailable = true;
                    }
                }
                Console.WriteLine("Update Checked");
                if (updateAvailable)
                {
                    Console.WriteLine("Update Available");
                    labelCreditsMadeBy.Invoke((Action)(() =>
                    {
                        labelCreditsMadeBy.Text += Environment.NewLine + Languages.Translate(Languages.L.ANewVersionOfTheApplicationIsAvailable);
                    }));
                }
            }
            catch (Exception ex)
            {
                //No internet, GitHub rate limit, unreadable tag... The user does not need an error at every start
                Console.WriteLine("Update check failed: " + ex.Message);
                return;
            }
        }

        /// <summary>
        /// Main Form Load. Loads settings, sets up language and proper scaling.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            FormManagement.LoadForm(this);
            FormUISetUpLanguages();
            scaling = new FontScaling(this); //Get scaling ready
            hashSelector.SelectedIndex = 0;
        }

        /// <summary>
        /// Saves log to a .txt file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSaveLog_Click(object sender, EventArgs e)
        {
            FormManagement.SaveLog(listBoxLog, this);
        }

        /// <summary>
        /// Saves settings before closing the program
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Settings.SaveSettings();
        }
    }
}
