/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Methods used in all Forms for easier management
 *@file: FormManagement.cs
 */

using Microsoft.Win32;
using System;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static HashTester.Settings;

namespace HashTester
{
    public static class FormManagement
    {
        #region Private
        //private form setup
        private static FileChecksum form_fileChecksum;
        private static FormGradual form_gradual;
        private static HashingCollisionForm form_hashingCollision;
        private static PasswordForm form_passwordForm;
        private static SaltAndPepperTester form_saltAndPepperTester;
        private static SaltAndPepperSetup form_saltAndPepperSetup;
        private static ThreadsForm form_threadsForm;
        private static UIUpdateFrequency form_uiUpdateFrequency;
        private static MultipleHashing form_multipleHashing;

        #endregion

        #region GetSet

        public static FileChecksum Form_FileChecksum
        {
            get { return form_fileChecksum; }
            set { form_fileChecksum = value; }
        }

        public static FormGradual Form_Gradual
        {
            get { return form_gradual; }
            set { form_gradual = value; }
        }

        public static HashingCollisionForm Form_HashingCollision
        {
            get { return form_hashingCollision; }
            set { form_hashingCollision = value; }
        }

        public static PasswordForm Form_PasswordForm
        {
            get { return form_passwordForm; }
            set { form_passwordForm = value; }
        }

        public static SaltAndPepperTester Form_SaltAndPepperTester
        {
            get { return form_saltAndPepperTester; }
            set { form_saltAndPepperTester = value; }
        }

        public static SaltAndPepperSetup Form_SaltAndPepperSetup
        {
            get { return form_saltAndPepperSetup; }
            set { form_saltAndPepperSetup = value; }
        }

        public static ThreadsForm Form_ThreadsForm
        {
            get { return form_threadsForm; }
            set { form_threadsForm = value; }
        }

        public static UIUpdateFrequency Form_UIUpdateFrequency
        {
            get { return form_uiUpdateFrequency; }
            set { form_uiUpdateFrequency = value; }
        }

        public static MultipleHashing Form_MultipleHashing
        {
            get { return form_multipleHashing; }
            set { form_multipleHashing = value; }
        }

        public enum Forms
        {
            FileChecksum,
            Gradual,
            HashingCollision,
            PasswordForm,
            SaltAndPepper,
            SaltAndPepperTester,
            SaltAndPepperSetup,
            ThreadsForm,
            UIUpdateFrequency,
            MultipleHashing
        }

        /// <summary>
        /// The form is already open: restores it if minimized and brings it to the front
        /// </summary>
        private static DialogResult ActivateOpenForm(Form openForm)
        {
            if (openForm.WindowState == FormWindowState.Minimized) openForm.WindowState = FormWindowState.Normal;
            openForm.Activate();
            return DialogResult.None;
        }

        public static DialogResult SpawnForm(Forms formType, bool modal = false)
        {
            Form form = null;


            switch (formType)
            {
                case Forms.FileChecksum:
                    if (Form_FileChecksum != null && !Form_FileChecksum.IsDisposed) return ActivateOpenForm(Form_FileChecksum);
                    Form_FileChecksum = new FileChecksum();
                    form = Form_FileChecksum;
                    break;

                case Forms.Gradual:
                    if (Form_Gradual != null && !Form_Gradual.IsDisposed) return ActivateOpenForm(Form_Gradual);
                    Form_Gradual = new FormGradual();
                    form = Form_Gradual;
                    break;

                case Forms.HashingCollision:
                    if (Form_HashingCollision != null && !Form_HashingCollision.IsDisposed) return ActivateOpenForm(Form_HashingCollision);
                    Form_HashingCollision = new HashingCollisionForm();
                    form = Form_HashingCollision;
                    break;

                case Forms.PasswordForm:
                    if (Form_PasswordForm != null && !Form_PasswordForm.IsDisposed) return ActivateOpenForm(Form_PasswordForm);
                    Form_PasswordForm = new PasswordForm();
                    form = Form_PasswordForm;
                    break;

                case Forms.SaltAndPepperTester:
                    if (Form_SaltAndPepperTester != null && !Form_SaltAndPepperTester.IsDisposed) return ActivateOpenForm(Form_SaltAndPepperTester);
                    Form_SaltAndPepperTester = new SaltAndPepperTester();
                    form = Form_SaltAndPepperTester;
                    break;

                case Forms.SaltAndPepperSetup:
                    if (Form_SaltAndPepperSetup != null && !Form_SaltAndPepperSetup.IsDisposed) return ActivateOpenForm(Form_SaltAndPepperSetup);
                    Form_SaltAndPepperSetup = new SaltAndPepperSetup();
                    form = Form_SaltAndPepperSetup;
                    break;

                case Forms.ThreadsForm:
                    if (Form_ThreadsForm != null && !Form_ThreadsForm.IsDisposed) return ActivateOpenForm(Form_ThreadsForm);
                    Form_ThreadsForm = new ThreadsForm();
                    form = Form_ThreadsForm;
                    break;

                case Forms.UIUpdateFrequency:
                    if (Form_UIUpdateFrequency != null && !Form_UIUpdateFrequency.IsDisposed) return ActivateOpenForm(Form_UIUpdateFrequency);
                    Form_UIUpdateFrequency = new UIUpdateFrequency();
                    form = Form_UIUpdateFrequency;
                    break;

                case Forms.MultipleHashing:
                    if (Form_MultipleHashing != null && !Form_MultipleHashing.IsDisposed) return ActivateOpenForm(Form_MultipleHashing);
                    Form_MultipleHashing = new MultipleHashing();
                    form = Form_MultipleHashing;
                    break;
            }

            if (form == null) return DialogResult.None;
            form.StartPosition = FormStartPosition.CenterScreen;
            if (!modal)
            {
                form.Show();
                return DialogResult.None;
            }
            return form.ShowDialog();
        }



        #endregion

        #region Enum
        public enum FolderType
        {
            Base,
            Password,
            Collision,
            Log
        }
        #endregion

        /// <summary>
        /// Runs all methods needed to load any form
        /// </summary>
        /// <param name="form"></param>
        public static void LoadForm(Form form)
        {
            if (form is Form1 form1) //If Loading main form (Form1)
            {
                //This sequence is VERY important
                Settings.InitialFolderChecker();
                Settings.LoadSettings();
                Languages.LoadDictionary(Settings.SelectedLanguage);                                
                form1.Name = Languages.Translate(Languages.L.Hashtester);
                form1.Text = Languages.Translate(Languages.L.Hashtester); //Window title (Name is not shown)
                //Github Check runs on different thread
                Task.Run(async () =>
                {
                    await form1.CheckForUpdates();
                });
            }
            //Global form start            
            StripMenu.LoadStripMenu(form);
            FontScaling formScaling = new FontScaling(form);
            FormTagGiver(form);
            FormManagement.SetUpFormTheme(form);
        }

        /// <summary>
        /// Saves log from a listbox to a wanted .txt file
        /// </summary>
        /// <param name="listbox">Listbox you want to save from</param>
        /// <param name="form">In what form is the wanted listbox</param>
        public static void SaveLog(ListBox listbox, Form form)
        {
            if (listbox.Items.Count == 0)
            {
                MessageBox.Show(Languages.TranslateOrDefault("LogIsEmpty", "The log is empty, there is nothing to save."), Languages.Translate(Languages.L.Info), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Settings.DirectoryPathToLogs;
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.FileName = "log.txt";
            saveFileDialog.AddExtension = true;
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine(Languages.Translate(Languages.L.LogSavedOn) + ": " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                        writer.WriteLine(Languages.Translate(Languages.L.LogSavedFrom) + ": " + form.Name);
                        foreach (object item in listbox.Items)
                        {
                            writer.WriteLine(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    //Locked file, no permission, full disk...
                    MessageBox.Show(Languages.Translate(Languages.L.AnErrorHasOccuredInTheProgram) + Environment.NewLine + ex.Message, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                MessageBox.Show(Languages.Translate(Languages.L.LogSaveSuccessfully), Languages.Translate(Languages.L.Saved), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else MessageBox.Show(Languages.Translate(Languages.L.LogSaveAbbandoned), Languages.Translate(Languages.L.Abandoned), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Returns number of threads to use from Settings. If multithreading is false, returns 1
        /// </summary>
        /// <returns></returns>
        public static int NumberOfThreadsToUse()
        {
            int percentage = Settings.ThreadsUsagePercentage;
            if (percentage == 0) return 1; //Single Thread
            return (int)Math.Ceiling(percentage / 100.0 * Environment.ProcessorCount);
        }

        /// <summary>
        /// Returns if multithread should be used
        /// </summary>
        /// <returns></returns>
        public static bool UseMultiThread()
        {
            int threadsTemp = FormManagement.NumberOfThreadsToUse(); //There is no need to use multiThread if youre gonna just use 1 thread (smart I know)
            //Console.WriteLine("FormManagement.NumberOfThreadsToUse(): " + FormManagement.NumberOfThreadsToUse());
            if (threadsTemp == 1)
            {
                return false;
            }
            else return true;
        }

        #region FormTheme

        /// <summary>
        /// Returns if light mode should be used (otherwise a dark mode will be used)
        /// </summary>
        public static bool UseLightMode()
        {
            switch (Settings.VisualMode)
            {
                case Settings.VisualModeEnum.System: return RegistryUseLightMode();
                case Settings.VisualModeEnum.Light: return true;
                case Settings.VisualModeEnum.Dark: return false;
                default: return true;
            }
        }


        /// <summary>
        /// Checks registry for Light mode preference
        /// </summary>
        /// <returns>false means dark mode</returns>
        private static bool RegistryUseLightMode()
        {
            string registryKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
            string valueName = "AppsUseLightTheme";

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryKey))
            {
                if (key != null)
                {
                    object value = key.GetValue(valueName);
                    if (value is int intValue)
                    {
                        if (intValue == 1) return true;
                        else return false;
                    }
                }
            }
            Console.WriteLine("Couldnt find Registry for AppsUseLightTheme.");
            Console.WriteLine("Settings theme as light");
            return true;
        }

        /// <summary>
        /// Sets up dark/white mode for a form
        /// </summary>
        /// <param name="form"></param>
        public static void SetUpFormTheme(Form form)
        {
            Color controlColor;
            Color controlText;
            Color windows;
            Color windowsText;
            Color borderColor;
            bool lightMode = true;
            if (UseLightMode()) //Light Theme
            {
                controlColor = SystemColors.Control;
                controlText = SystemColors.ControlText;
                windows = SystemColors.Window;
                windowsText = SystemColors.WindowText;
                borderColor = SystemColors.ControlDarkDark;
            }
            else //Dark Theme
            {
                lightMode = false;
                controlColor = Color.FromArgb(45, 45, 48);
                controlText = Color.WhiteSmoke;
                windows = Color.FromArgb(30, 30, 30);
                windowsText = Color.WhiteSmoke;
                borderColor = SystemColors.ControlLight;
            }
            form.BackColor = controlColor;
            ApplyThemeRecursive(form, controlColor, controlText, windows, windowsText, borderColor, lightMode);
        }

        /// <summary>
        /// Sets up light/dark mode for all components of a Form (recursively)
        /// Is called from SetUpFormTheme
        /// </summary>
        /// <param name="control"></param>
        /// <param name="controlColor"></param>
        /// <param name="controlText"></param>
        /// <param name="windows"></param>
        /// <param name="windowsText"></param>
        /// <param name="borderColor"></param>
        /// <param name="lightMode"></param>
        public static void ApplyThemeRecursive(Control control, Color controlColor, Color controlText, Color windows, Color windowsText, Color borderColor, bool lightMode)
        {
            if (control == null) return;
            switch (control)
            {
                case Label label:
                    label.BackColor = controlColor;
                    label.ForeColor = controlText;
                    break;
                case Button button:
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 1;
                    button.FlatAppearance.BorderColor = borderColor;
                    break;
                case CheckBox checkBox:
                    control.BackColor = controlColor; //background
                    control.ForeColor = controlText; //text
                    break;
                case RadioButton radioButton:
                    control.BackColor = controlColor; //background
                    control.ForeColor = controlText; //text
                    break;
                case GroupBox groupBox:
                    groupBox.BackColor = controlColor;
                    groupBox.ForeColor = controlText;
                    break;
                case ProgressBar progressBar:
                    control.BackColor = controlColor; //background
                    control.ForeColor = Color.Green; //text
                    break;
                case ToolStrip toolStrip:
                    toolStrip.Renderer = new ToolStripProfessionalRenderer(new CustomColorTable(!lightMode));
                    ApplyThemeToMenu(toolStrip, controlColor, controlText);
                    break;
                case TableLayoutPanel tableLayoutPanel:
                    control.BackColor = controlColor; //background
                    break;
                default:
                    control.BackColor = windows; //background
                    control.ForeColor = windowsText; //text
                    break;
            }
            foreach (Control child in control.Controls)
            {
                ApplyThemeRecursive(child, controlColor, controlText, windows, windowsText, borderColor, lightMode);
            }
        }

        /// <summary>
        /// Aplies white/dark theme to form
        /// </summary>
        /// <param name="menuStrip"></param>
        /// <param name="backColor"></param>
        /// <param name="textColor"></param>
        private static void ApplyThemeToMenu(ToolStrip menuStrip, Color backColor, Color textColor)
        {
            menuStrip.BackColor = backColor;
            menuStrip.ForeColor = textColor;

            foreach (ToolStripItem item in menuStrip.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    ApplyThemeToMenuItem(menuItem, backColor, textColor); //Dont worry, it stops...one day
                }
                else //Separator, status label...
                {
                    item.BackColor = backColor;
                    item.ForeColor = textColor;
                }
            }
        }

        /// <summary>
        /// Aplies white/dark theme to strip menu
        /// </summary>
        /// <param name="menuItem"></param>
        /// <param name="backColor"></param>
        /// <param name="textColor"></param>
        private static void ApplyThemeToMenuItem(ToolStripMenuItem menuItem, Color backColor, Color textColor)
        {
            menuItem.BackColor = backColor;
            menuItem.ForeColor = textColor;

            foreach (ToolStripItem subItem in menuItem.DropDownItems)
            {
                if (subItem is ToolStripMenuItem subMenuItem)
                {
                    ApplyThemeToMenuItem(subMenuItem, backColor, textColor);
                }
            }
        }


        #endregion

        #region Converters

        /// <summary>
        /// Converts string to hex
        /// </summary>
        /// <param name="text">Input string</param>
        /// <returns></returns>
        public static string ConvertStringToHex(string text)
        {
            if (text == null) return string.Empty;
            var hexBuilder = new StringBuilder();
            foreach (byte b in Encoding.UTF8.GetBytes(text)) //Hashes are made from UTF-8 bytes, not from UTF-16 code units
            {
                hexBuilder.AppendFormat("{0:x2}", b);
            }
            return hexBuilder.ToString();
        }

        #endregion

        #region Reloads

        /// <summary>
        /// Reloads one Form 
        /// </summary>
        /// <param name="form"></param>
        public static void ReloadFormLanguage(Form form)
        {
            if (form == null || form.IsDisposed) return;

            form.SuspendLayout();
            Console.WriteLine("Reloading form language: " + Settings.SelectedLanguage);
            ReloadControl(form); //Title of the window
            ReloadControls(form); //Reload all controls with the new language
            if (form is ThreadsForm threadsForm) //The form that is being reloaded, not the one that happens to be active
            {
                threadsForm.SetCPUInfo();
            }
            form.ResumeLayout(true);
            form.PerformLayout();
            form.Invalidate(true);
        }

        /// <summary>
        /// Recursively reloads controls
        /// </summary>
        /// <param name="parent"></param>
        private static void ReloadControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                ReloadControl(c);
                if (c.HasChildren)
                {
                    ReloadControls(c);
                }
            }
        }


        /// <summary>
        /// Reloads specific Controls (some aditional cases)
        /// Use AccessibleDescription as special ID
        /// </summary>
        /// <param name="c"></param>
        private static void ReloadControl(Control c)
        {
            if (!string.IsNullOrEmpty(c.AccessibleDescription)) //Special case for PasswordForm
            {
                Console.WriteLine("AccessibleDescription: " + c.AccessibleDescription);
                switch (c.AccessibleDescription) //used for special ID
                {
                    case "PasswordSmall":
                        {
                            c.Text = Languages.Translate(Languages.L.Lowercase) + " (26)";
                            break;
                        }
                    case "PasswordBig":
                        {
                            c.Text = Languages.Translate(Languages.L.Uppercase) + " (26)";
                            break;
                        }
                    case "PasswordNumber":
                        {
                            c.Text = Languages.Translate(Languages.L.Digits) + " (10)";
                            break;
                        }
                    case "PasswordSpecial":
                        {
                            c.Text = Languages.Translate(Languages.L.Specials) + " (33)";
                            break;
                        }
                    case "PasswordTimer":
                        {
                            string[] temp = c.Text.Split(':');
                            c.Text = Languages.Translate(Languages.L.Timer) + ": " + temp[temp.Length - 1]; //Keeps the current data
                            break;
                        }
                    case "PasswordAttempts":
                        {
                            string[] temp = c.Text.Split(':');
                            c.Text = Languages.Translate(Languages.L.Attempts) + ": " + temp[temp.Length - 1]; //Keeps the current data
                            break;
                        }
                    case "PasswordAvg":
                        {
                            string[] temp = c.Text.Split(':');
                            c.Text = Languages.Translate(Languages.L.AverageSpeed) + ": " + temp[temp.Length - 1]; //Keeps the current data
                            break;
                        }
                    case "PasswordSpeed":
                        {
                            string[] temp = c.Text.Split(':');
                            c.Text = Languages.Translate(Languages.L.CurrentSpeed) + ": " + temp[temp.Length - 1]; //Keeps the current data
                            break;
                        }
                    default: break;
                }
            }
            //Standard translation from tag
            if (c.Tag is string tag && !string.IsNullOrEmpty(tag))
            {
                switch (c)
                {
                    case ToolStrip ts:
                        ReloadToolStrip(ts);
                        break;
                    default:
                        c.Text = Languages.TranslateFromTag(tag);
                        break;
                }
            }
        }

        /// <summary>
        /// Reloads whole toolstrip
        /// </summary>
        /// <param name="ts"></param>
        private static void ReloadToolStrip(ToolStrip ts)
        {
            foreach (ToolStripItem item in ts.Items)
            {
                ReloadToolStripItem(item);
            }
        }

        /// <summary>
        /// Recursively reloads tool strip item
        /// </summary>
        /// <param name="item"></param>
        private static void ReloadToolStripItem(ToolStripItem item)
        {
            string tag = item.Tag as string;
            if (!string.IsNullOrEmpty(tag)) item.Text = Languages.TranslateFromTag(tag); //Items without a tag (separators...) keep their text

            if (item is ToolStripDropDownItem dd)
            {
                foreach (ToolStripItem sub in dd.DropDownItems)
                {
                    ReloadToolStripItem(sub);
                }
            }
        }

        /// <summary>
        /// Reloads all active forms in a specific way
        /// </summary>
        /// <param name="reloadStripMenu"></param>
        /// <param name="reloadTheme"></param>
        /// <param name="reloadLanguage"></param>
        public static void ReloadAllForms(bool reloadStripMenu, bool reloadTheme, bool reloadLanguage)
        {
            if (!reloadStripMenu && !reloadTheme && !reloadLanguage)
            {
                return; //nothing to do nothing to see
            }
            foreach (Form form in Application.OpenForms)
            {
                if (reloadStripMenu)
                {
                    StripMenu.ReloadStripMenu(form); //Reload StripMenu
                }
                if (reloadTheme)
                {
                    FormManagement.SetUpFormTheme(form); //Reload Theme
                }
                if (reloadLanguage)
                {
                    FormManagement.ReloadFormLanguage(form); //Reload Language
                }
            }
        }

        #endregion

        #region The Tag Giver

        /// <summary>
        /// Tags all controls for language ID
        /// </summary>
        /// <param name="form"></param>
        public static void FormTagGiver(Form form)
        {
            if (form == null) return;

            GiveTagControl(form);
        }

        /// <summary>
        /// Sub method for FormTagGiver 
        /// </summary>
        /// <param name="control"></param>
        private static void GiveTagControl(Control control)
        {
            if (control == null) return;
            if (control is ToolStrip ts)
            {
                GiveTagStrip(ts);
            }
            else
            {
                control.Tag = Languages.GetKeyFromText(control.Text);
            }
            foreach (Control child in control.Controls)
            {
                GiveTagControl(child);
            }
        }

        /// <summary>
        /// Gives tag to whole strip menu
        /// </summary>
        /// <param name="ts"></param>
        private static void GiveTagStrip(ToolStrip ts)
        {
            foreach (ToolStripItem item in ts.Items)
            {
                GiveTagStripItem(item);
            }
        }

        /// <summary>
        /// Gives tag to strip items
        /// </summary>
        /// <param name="item"></param>
        private static void GiveTagStripItem(ToolStripItem item)
        {
            item.Tag = Languages.GetKeyFromText(item.Text);

            if (item is ToolStripDropDownItem dd)
            {
                foreach (ToolStripItem sub in dd.DropDownItems)
                {
                    GiveTagStripItem(sub);
                }
            }
        }

        #endregion //The Tag Giver

    }
}
