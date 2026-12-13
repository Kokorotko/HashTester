/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Form UI for Salt And Pepper script
 *@file: SaltAndPepperTester.cs
 */

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HashTester
{
    public partial class SaltAndPepperTester: Form
    {
        Hasher.HashingAlgorithm algorithm;
        Hasher hasher = new Hasher();
        SaltAndPepper saltAndPepper = new SaltAndPepper();
        public SaltAndPepperTester()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Hashes input text with salt (UI checkbox)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonHashSimpleText_Click(object sender, EventArgs e)
        {
            bool askForSaltPepper = false;
            if (checkBoxUseSalt.Checked || checkBoxUsePepper.Checked) askForSaltPepper = true;
            ProcessingHash(textHashSimple.Text, algorithm, askForSaltPepper);
        }


        /// <summary>
        /// Selects algorithm based on ComboBox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void hashSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            algorithm = (Hasher.HashingAlgorithm)hashSelector.SelectedIndex;
        }


        /// <summary>
        /// Main hashing method for Salt/Pepper
        /// If Salt/Pepper is selected with checkbox, opens up a AskForSaltPepper Form
        /// </summary>
        /// <param name="originalText"></param>
        /// <param name="algorithm"></param>
        /// <param name="askForSaltPepper"></param>
        private void ProcessingHash(string originalText, Hasher.HashingAlgorithm algorithm, bool askForSaltPepper)
        {
            bool usingSaltAndPepper = false;
            string salt = "";
            string pepper = "";
            string hashID = "";
            string hash = "";
            OutputHandler outputHandler = new OutputHandler(algorithm);
            if (askForSaltPepper) usingSaltAndPepper = hasher.IsUsingSaltAndPepper(checkBoxUseSalt.Checked, checkBoxUsePepper.Checked, out salt, out pepper, out hashID);
            if (askForSaltPepper && !usingSaltAndPepper && hasher.LastSaltPepperDialogCancelled) return; //Dialog was cancelled, do not print unsalted hash
            if (usingSaltAndPepper)
            {
                if (Settings.ShowLog)
                {
                    if (!String.IsNullOrEmpty(salt)) listBoxLog.Items.Add(Languages.Translate(Languages.L.Salt) + ": " + salt);
                    if (!String.IsNullOrEmpty(pepper)) listBoxLog.Items.Add(Languages.Translate(Languages.L.Pepper) + ": " + pepper);
                    if (!String.IsNullOrEmpty(hashID)) listBoxLog.Items.Add(Languages.Translate(Languages.L.Hashid) + ": " + hashID);
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                hash = hasher.HashSaltPepper(originalText, checkBoxUseSalt.Checked, checkBoxUsePepper.Checked, salt, pepper, algorithm);
            }
            else
            {
                hash = hasher.Hash(originalText, algorithm);
            }
            string outputString = outputHandler.OutputStyleString(originalText, hash, 1, checkBoxUseSalt.Checked, checkBoxUsePepper.Checked, salt, pepper);
            outputHandler.OutputTypeShow(outputString, listBoxLog);
        }
        

        /// <summary>
        /// Clears log
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonClearListBox_Click(object sender, EventArgs e)
        {
            listBoxLog.Items.Clear();
        }

        /// <summary>
        /// Saves Log to .txt
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSaveLog_Click(object sender, EventArgs e)
        {
            FormManagement.SaveLog(listBoxLog, this);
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
                else MessageBox.Show(Languages.Translate(Languages.L.PleaseSelectAnItemFromTheLogListboxBeforeCopying),Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show(Languages.Translate(Languages.L.FailedToCopyToClipboard), Languages.Translate(Languages.L.ClipboardError), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaltAndPepperForm_Load(object sender, EventArgs e)
        {
            hashSelector.SelectedIndex = 0;
            FormManagement.LoadForm(this);
            #region Languages
            this.Name = Languages.Translate(Languages.L.SaltAndPepperTester);
            buttonHashSimpleText.Text = Languages.Translate(Languages.L.HashText);
            checkBoxUsePepper.Text = Languages.Translate(Languages.L.UsePepper) + "*";
            checkBoxUseSalt.Text = Languages.Translate(Languages.L.UseSalt) + "*";
            label1.Text = "*" + Languages.Translate(Languages.L.HasPriorityOverSettings);
            labelAlgorithm.Text = Languages.Translate(Languages.L.Algorithm);
            buttonClearListBox.Text = Languages.Translate(Languages.L.ClearListbox);
            buttonSaveLog.Text = Languages.Translate(Languages.L.SaveLog);
            buttonClipboard.Text = Languages.Translate(Languages.L.Clipboard);
            groupBoxTester.Text = Languages.Translate(Languages.L.PasswordTester);
            groupBoxShowInfo.Text = Languages.Translate(Languages.L.ShowInfo);
            labelName.Text = Languages.Translate(Languages.L.Username);
            labelPassword.Text = Languages.Translate(Languages.L.Password);
            buttonRegister.Text = Languages.Translate(Languages.L.Register);
            buttonLogin.Text = Languages.Translate(Languages.L.Login);
            buttonRemove.Text = Languages.Translate(Languages.L.Remove);
            buttonRemoveAll.Text = Languages.Translate(Languages.L.RemoveAll);
            buttonShowRegistrered.Text = Languages.Translate(Languages.L.ShowAllRegisteredUsers);
            buttonInfoID.Text = Languages.Translate(Languages.L.InfoAboutTheId);
            buttonShowAllID.Text = Languages.Translate(Languages.L.ShowAllId);
            buttonDeleteAllHashID.Text = Languages.Translate(Languages.L.DeleteAllId);
            #endregion
        }

        /// <summary>
        /// Button Register, registers new login to .txt
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            //Check UI
            if (String.IsNullOrEmpty(textBoxName.Text))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseWriteNameIntoTheNameTextbox), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (String.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseWritePasswordIntoThePasswordTextbox), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //Name is saved as name==hashID==algorithm==hash, "==" would break the format and "//" is a comment
            if (String.IsNullOrWhiteSpace(textBoxName.Text) || textBoxName.Text.Contains("==") || textBoxName.Text.StartsWith("//"))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterValidValues), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //checkIfThereIsAlreadyUserWithTheSameName            
            if (!saltAndPepper.CheckIfPasswordTesterExists(true)) return;
            Register();
        }

        /// <summary>
        /// Removes a registry from the .txt
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxName.Text))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseWriteNameIntoTheNameTextbox), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(Languages.Translate(Languages.L.DoYouReallyWantToDeleteThisRegistryFromTheDatabase), Languages.Translate(Languages.L.Warning), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                if (!saltAndPepper.CheckIfPasswordTesterExists(true)) return;
                if (RemoveSingle())
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.RegistryDeletedSuccessfully));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    MessageBox.Show(Languages.Translate(Languages.L.RegistryDeletedSuccessfully), Languages.Translate(Languages.L.Success), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.CouldNotFindTheRegistryToDelete));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    MessageBox.Show(Languages.Translate(Languages.L.CouldNotFindTheRegistryToDelete), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        /// <summary>
        /// Tries to log in with a name and password
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void buttonLogin_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxName.Text))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseWriteNameIntoTheNameTextbox), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (String.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseWritePasswordIntoThePasswordTextbox), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!saltAndPepper.CheckIfPasswordTesterExists(true)) return;
            buttonLogin.Enabled = false; //Searching for pepper can take a while
            try
            {
                if (await Login())
                {
                    if (loginDisplayMessage) MessageBox.Show(Languages.Translate(Languages.L.LoggedInSuccessfully), Languages.Translate(Languages.L.Success), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (loginDisplayMessage) MessageBox.Show(Languages.Translate(Languages.L.WrongPassword), Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed) buttonLogin.Enabled = true;
            }
        }

        /// <summary>
        /// Grabs info about a specific ID and shows it
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e) //Info about ID
        {
            if (String.IsNullOrEmpty(textBoxHashID.Text))
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseWriteHashidIntoTheTextbox), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<string> info = ShowIDInfo();
            if (info.Count == 0)
            {
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(Languages.Translate(Languages.L.ThereAreNoInformationsToShowAboutHashid));
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                MessageBox.Show(Languages.Translate(Languages.L.ThereAreNoInformationsToShowAboutHashid), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string s = "";
            for(int i = 0; i < info.Count(); i++)
            {
                if (Settings.ShowLog) listBoxLog.Items.Add(info[i]);
                s += info[i] + Environment.NewLine;
            }            
            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            MessageBox.Show(s, Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }        

        /// <summary>
        /// Shows all IDs in the registry
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonShowAllID_Click(object sender, EventArgs e) //Show all Registered Users
        {
            if (!saltAndPepper.CheckIfPasswordTesterExists(true)) return;
            List<string> allHashID = ShowAllRegisteredUsers();           
            if (allHashID.Count <= 0)
            {
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(Languages.Translate(Languages.L.ThereAreNoRegisteredUsersInDatabase));
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                MessageBox.Show(Languages.Translate(Languages.L.ThereAreNoRegisteredUsersInDatabase), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string s = "";
            for(int i = 0; i < allHashID.Count(); i++)
            {
                if (Settings.ShowLog) listBoxLog.Items.Add(allHashID[i]);
                s += allHashID[i] + Environment.NewLine;
            }
            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            MessageBox.Show(s, Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Resets registry file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonRemoveAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Languages.Translate(Languages.L.DoYouReallyWantToDeleteTheEntireDatabase), Languages.Translate(Languages.L.Warning), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                string path = Path.Combine(Settings.DirectoryToPasswordTester, "nameTable.txt");
                if (File.Exists(path)) File.Delete(path);
                saltAndPepper.GenerateNameTableFile();
                MessageBox.Show(Languages.Translate(Languages.L.DatabaseDeletedSuccessfully), Languages.Translate(Languages.L.Success), MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(Languages.Translate(Languages.L.DatabaseDeletedSuccessfully));
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
            }
            else MessageBox.Show(Languages.Translate(Languages.L.Aborted), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Shows all IDs in the registry
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonShowAllID_Click_1(object sender, EventArgs e) //Show All ID
        {
            string[] fileNames = Directory.GetFiles(Settings.DirectoryToHashData)
                              .Select(Path.GetFileName)
                              .ToArray();
            if (fileNames.Count() <= 0)
            {
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(Languages.Translate(Languages.L.ThereAreNoIdsToShow));
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                MessageBox.Show(Languages.Translate(Languages.L.ThereAreNoIdsToShow), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string s = "";
            for (int i = 0; i < fileNames.Count(); i++)
            {
                string temp = Path.GetFileNameWithoutExtension(fileNames[i]);
                if (Settings.ShowLog) listBoxLog.Items.Add(temp);
                s += temp + Environment.NewLine;
            }
            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            MessageBox.Show(s, Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Adds username and password to the registry file
        /// </summary>
        /// <returns></returns>
        private bool Register()
        {
            string pathToFile = Path.Combine(Settings.DirectoryToPasswordTester, "nameTable.txt");
            string name = textBoxName.Text;
            string passwordHash = "";
            bool useSalt = checkBoxUseSalt.Checked;
            bool usePepper = checkBoxUsePepper.Checked;
            string salt = "";
            string pepper = "";
            string hashID = "";
            using (StreamReader reader = new StreamReader(pathToFile))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] split = line.Split(new string[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                    if (!String.IsNullOrEmpty(line) && !line.StartsWith("//"))
                    {
                        if (split.Length > 0 && split[0] == name)
                        {
                            MessageBox.Show(Languages.Translate(Languages.L.ThisNameIsAlreadyRegistered), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.ThisNameIsAlreadyRegistered));
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                            return false;
                        }
                    }
                }
            }
            //Register
            if (!hasher.IsUsingSaltAndPepper(checkBoxUseSalt.Checked, checkBoxUsePepper.Checked, textBoxName.Text, out salt, out pepper, out hashID))
            {
                if (hasher.LastSaltPepperDialogCancelled) //Cancelled dialog means cancelled registration, not "register without salt"
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.InputCancelled));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    return false;
                }
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(Languages.Translate(Languages.L.NotUsingSaltAndPepper));
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                hashID = "null";
                usePepper = false;
                useSalt = false;
            }
            else if (String.IsNullOrEmpty(hashID))
            {
                //Without hashID the salt/pepper is not saved and the user could never log in, empty hashID would also break the nameTable format
                hashID = "null";
                usePepper = false;
                useSalt = false;
            }
            else if (pepper.Length > Hasher.MaxPepperLengthToCheck)
            {
                //Login searches the pepper by brute force and would never find such a long one
                MessageBox.Show(Languages.TranslateOrDefault("PepperTooLongToVerify", "Pepper is too long. Login can verify only pepper up to " + Hasher.MaxPepperLengthToCheck + " characters."), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                string tooLongPath = Path.Combine(Settings.DirectoryToHashData, hashID + ".txt");
                if (File.Exists(tooLongPath)) File.Delete(tooLongPath);
                return false;
            }
            passwordHash = hasher.HashSaltPepper(textBoxPassword.Text, useSalt, usePepper, salt, pepper, (Hasher.HashingAlgorithm)hashSelector.SelectedIndex);
            if (Settings.ShowLog)
            {
                listBoxLog.Items.Add(Languages.Translate(Languages.L.HashedPassword) + ": " + passwordHash);
                if (useSalt) listBoxLog.Items.Add(Languages.Translate(Languages.L.Salt) + ": " + salt);
                if (usePepper) listBoxLog.Items.Add(Languages.Translate(Languages.L.Pepper) + ": " + pepper);
                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            }
            using (StreamWriter writer = new StreamWriter(pathToFile, true))
            {
                string s = name + "==" + hashID + "==" + algorithm.ToString() + "==" + passwordHash;
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(s);
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                writer.WriteLine(s);
                MessageBox.Show(Languages.Translate(Languages.L.SuccesfullyRegistered), Languages.Translate(Languages.L.Registered), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return true;
        }

        /// <summary>
        /// Tries to log in using the registy
        /// </summary>
        /// <param name="displayMessage">Returns if the login was succesfull</param>
        /// <returns></returns>
        private bool loginDisplayMessage; //False when Login has already shown its own message

        private async Task<bool> Login()
        {
            loginDisplayMessage = true;
            bool foundName = false;
            Hasher.HashingAlgorithm usedAlgorithm = Hasher.HashingAlgorithm.MD5;
            string passwordHash = "";
            string hashID = "";
            string userPassword = textBoxPassword.Text;
            using (StreamReader reader = new StreamReader(Path.Combine(Settings.DirectoryToPasswordTester, "nameTable.txt")))
            {
                while (!reader.EndOfStream && !foundName)
                {
                    string line = reader.ReadLine();
                    if (!String.IsNullOrEmpty(line) && !line.StartsWith("//"))
                    {
                        string[] split = line.Split(new string[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                        if (split.Length >= 4 && split[0] == textBoxName.Text)
                        {
                            switch (split[2])
                            {
                                case "MD5": usedAlgorithm = Hasher.HashingAlgorithm.MD5; break;
                                case "SHA1": usedAlgorithm = Hasher.HashingAlgorithm.SHA1; break;
                                case "SHA256": usedAlgorithm = Hasher.HashingAlgorithm.SHA256; break;
                                case "SHA512": usedAlgorithm = Hasher.HashingAlgorithm.SHA512; break;
                                case "RIPEMD160": usedAlgorithm = Hasher.HashingAlgorithm.RIPEMD160; break;
                                case "CRC32": usedAlgorithm = Hasher.HashingAlgorithm.CRC32; break;
                            }                            
                            passwordHash = split[3];
                            hashID = split[1];
                            foundName = true;
                            if (Settings.ShowLog)
                            {
                                listBoxLog.Items.Add("Hash ID: " + hashID);
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.UsedAlgorithmForLogin) + ": " + usedAlgorithm);
                                listBoxLog.Items.Add(Languages.Translate(Languages.L.HashedPassword) + ": " + passwordHash);
                                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                            }
                        }
                    }
                }
            }
            if (!foundName)
            {
                MessageBox.Show(Languages.Translate(Languages.L.UsernameNotFoundInDatabase), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loginDisplayMessage = false;
                return false;
            }
            if(!string.IsNullOrEmpty(hashID) && hashID != "null")
            {
                hasher.LoadSalt(hashID, out string salt, out int pepperLength);
                if (!string.IsNullOrEmpty(salt))
                {
                    userPassword = salt + userPassword;
                    if (Settings.ShowLog) listBoxLog.Items.Add(Languages.Translate(Languages.L.UsedSalt) + ": " + salt);
                }
                if (pepperLength > Hasher.MaxPepperLengthToCheck)
                {
                    MessageBox.Show(Languages.TranslateOrDefault("PepperTooLongToVerify", "Pepper is too long. Login can verify only pepper up to " + Hasher.MaxPepperLengthToCheck + " characters."), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    loginDisplayMessage = false;
                    return false;
                }
                if (pepperLength > 0)
                {
                    string passwordWithSalt = userPassword; //Pepper is added after salt and password
                    string foundPepper = "";
                    bool pepperFound = await Task.Run(() => hasher.CheckPepper(passwordWithSalt, passwordHash, pepperLength, usedAlgorithm, out foundPepper)); //Brute force, keep it off the UI thread
                    if (pepperFound && !string.IsNullOrEmpty(foundPepper))
                    {
                        userPassword += foundPepper;
                        if (Settings.ShowLog) listBoxLog.Items.Add(Languages.Translate(Languages.L.UsedPepper) + ": " + foundPepper);
                    }
                }
                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            }
            if (Settings.ShowLog)
            {
                listBoxLog.Items.Add(Languages.Translate(Languages.L.FullInputPasswordBeforeHashing) + ": " + userPassword);
                listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            }
            return hasher.Hash(userPassword, usedAlgorithm) == passwordHash;
        }


        /// <summary>
        /// Removes a single registry from the file
        /// </summary>
        /// <returns></returns>
        private bool RemoveSingle()
        {
            string path = Path.Combine(Settings.DirectoryToPasswordTester, "nameTable.txt");
            string tempPath = Path.Combine(Path.GetDirectoryName(path), "nameTableTemp.txt");
            bool foundName = false;
            string removedHashID = "";
            List<string> keptLines = new List<string>();
            foreach (string line in File.ReadAllLines(path))
            {
                if (!foundName && !String.IsNullOrEmpty(line) && !line.StartsWith("//"))
                {
                    string[] split = line.Split(new string[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                    if (split.Length > 0 && split[0] == textBoxName.Text)
                    {
                        foundName = true;
                        if (split.Length > 1) removedHashID = split[1];
                        continue; //Only this line is dropped, comments and empty lines stay
                    }
                }
                keptLines.Add(line);
            }
            if (!foundName) return false; //Leave the file untouched
            File.WriteAllLines(tempPath, keptLines);
            File.Delete(path);
            File.Move(tempPath, path);
            //Delete salt/pepper file of the removed user, unless somebody else uses the same hashID
            if (!String.IsNullOrEmpty(removedHashID) && removedHashID != "null" && removedHashID.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
            {
                bool hashIDStillUsed = keptLines.Any(l =>
                {
                    if (String.IsNullOrEmpty(l) || l.StartsWith("//")) return false;
                    string[] sp = l.Split(new string[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                    return sp.Length > 1 && sp[1] == removedHashID;
                });
                string saltPath = Path.Combine(Settings.DirectoryToHashData, removedHashID + ".txt");
                if (!hashIDStillUsed && File.Exists(saltPath)) File.Delete(saltPath);
            }
            return true;
        }

        /// <summary>
        /// Removes users that use a hashID from nameTable.txt (used after all hashID files were deleted). Comments and users without hashID stay.
        /// </summary>
        private void RemoveUsersWithHashID()
        {
            string path = Path.Combine(Settings.DirectoryToPasswordTester, "nameTable.txt");
            if (!File.Exists(path)) return;
            List<string> keptLines = new List<string>();
            foreach (string line in File.ReadAllLines(path))
            {
                if (!String.IsNullOrEmpty(line) && !line.StartsWith("//"))
                {
                    string[] split = line.Split(new string[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                    if (split.Length >= 2 && split[1] != "null") continue;
                }
                keptLines.Add(line);
            }
            File.WriteAllLines(path, keptLines);
        }

        /// <summary>
        /// Shows all registered users
        /// </summary>
        /// <returns></returns>
        private List<string> ShowAllRegisteredUsers()
        {
            string path = Path.Combine(Settings.DirectoryToPasswordTester, "nameTable.txt");
            List<string> allHashID = new List<string>();
            using (StreamReader reader = new StreamReader(path))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (!String.IsNullOrEmpty(line) && !line.StartsWith("//"))
                    {
                        string[] split = line.Split(new string[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                        if (split.Length >= 2) allHashID.Add(Languages.Translate(Languages.L.Name) + ": " + split[0] + " hashID: " + split[1]); //Skip damaged lines
                    }
                }
            }
            return allHashID;
        }

        /// <summary>
        /// Shows info about a registry
        /// </summary>
        /// <returns></returns>
        private List<string> ShowIDInfo()
        {
            if (textBoxHashID.Text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return new List<string>(); //Not a valid hashID, nothing to show
            string pathNameTable = Path.Combine(Settings.DirectoryToPasswordTester, "nameTable.txt");
            string pathHashID = Path.Combine(Settings.DirectoryToHashData, textBoxHashID.Text + ".txt");
            bool foundIDinNameTable = false;
            List<string> info = new List<string>();
            //checkNameTable
            if (File.Exists(pathNameTable))
            {
                using (StreamReader reader = new StreamReader(pathNameTable))
                {
                    while (!reader.EndOfStream && !foundIDinNameTable)
                    {
                        string line = reader.ReadLine();
                        if (!String.IsNullOrEmpty(line) && !line.StartsWith("//")) //Do not read
                        {
                            string[] split = line.Split(new string[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                            if (split.Length >= 4 && split[1] == textBoxHashID.Text)
                            {
                                foundIDinNameTable = true;
                                info.Add(Languages.Translate(Languages.L.ThisIdIsAssociatedWithName) + ": " + split[0] + " " + Languages.Translate(Languages.L.AndHash) + ": " + split[3] + " (" + Languages.Translate(Languages.L.HashedWith) + ": " + split[2] + ")");
                            }
                        }
                    }
                }
                if (!foundIDinNameTable) info.Add(Languages.Translate(Languages.L.DidntFindAnyNameAssosiatedWithThisId));
            }
            else
            {
                saltAndPepper.GenerateNameTableFile();
                info.Add(Languages.Translate(Languages.L.CouldNotFindAnyPasswordAssosiatedWithThisHashid));
            }
            //check hashID           
            if (File.Exists(pathHashID))
            {
                hasher.LoadSalt(textBoxHashID.Text, out string salt, out int pepperLenght);
                if (!String.IsNullOrEmpty(salt)) info.Add(Languages.Translate(Languages.L.SaltSavedForThisId) + ": " + salt);
                if (pepperLenght > 0) info.Add(Languages.Translate(Languages.L.LenghtOfPepperUsedIs) + ": " + pepperLenght);
            }
            else
            {
                info.Add(Languages.Translate(Languages.L.CouldNotFindAnySaltpepperAssosiatedWithThisHashid));
            }
            return info;
        }

        /// <summary>
        /// Deletes all HashIDs in the registry
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonDeleteAllHashID_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Languages.Translate(Languages.L.DoYouReallyWantToDeleteTheAllHashid), Languages.Translate(Languages.L.Warning), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                string[] fileNames = Directory.GetFiles(Settings.DirectoryToHashData).ToArray();
                if (fileNames.Count() <= 0)
                {
                    if (Settings.ShowLog)
                    {
                        listBoxLog.Items.Add(Languages.Translate(Languages.L.ThereAreNoIdsToShow));
                        listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                    }
                    MessageBox.Show(Languages.Translate(Languages.L.ThereAreNoHashids), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                for (int i = 0; i < fileNames.Count(); i++)
                {
                    File.Delete(fileNames[i]);
                }
                RemoveUsersWithHashID(); //Their salt/pepper is gone, they could never log in again
                if (Settings.ShowLog)
                {
                    listBoxLog.Items.Add(Languages.Translate(Languages.L.AllHashidDeletedSuccessfully));
                    listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
                }
                MessageBox.Show(Languages.Translate(Languages.L.AllHashidDeletedSuccessfully), Languages.Translate(Languages.L.Success), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else MessageBox.Show(Languages.Translate(Languages.L.Aborted), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);            
        }
    }
}
