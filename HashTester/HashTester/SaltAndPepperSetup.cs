/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: UI Form for salt and pepper setup
 *@file: SaltAndPepperSetup.cs
 */

using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HashTester
{
    public partial class SaltAndPepperSetup : Form
    {
        /// <summary>
        /// Constructor takes idea from settings
        /// </summary>
        public SaltAndPepperSetup()
        {
            InitializeComponent();
            if (Settings.UseSalt) groupBoxSalt.Enabled = true;
            if (Settings.UsePepper) groupBoxPepper.Enabled = true;
            textBoxHashID.Text = SetHashID();
        }

        /// <summary>
        /// Constructor takes idea from UI
        /// </summary>
        public SaltAndPepperSetup(bool useSalt, bool usePepper)
        {
            InitializeComponent();
            if (useSalt) groupBoxSalt.Enabled = true;
            if (usePepper) groupBoxPepper.Enabled = true;
            textBoxHashID.Text = SetHashID();
        }

        /// <summary>
        /// Constructor takes idea from UI and sets hashID
        /// </summary>
        public SaltAndPepperSetup(bool useSalt, bool usePepper, string hashID)
        {
            InitializeComponent();
            if (useSalt) groupBoxSalt.Enabled = true;
            if (usePepper) groupBoxPepper.Enabled = true;
            if (!String.IsNullOrEmpty(hashID)) textBoxHashID.Text = SetHashID(hashID);
            else textBoxHashID.Text = SetHashID();
        }

        /// <summary>
        /// Main form load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaltAndPepperQuestion_Load(object sender, EventArgs e)
        {
            FormManagement.LoadForm(this);
            #region Languages
            this.Name = Languages.Translate(Languages.L.SaltAndPepperChooser);
            groupBoxSalt.Text = Languages.Translate(Languages.L.Salt);
            groupBoxPepper.Text = Languages.Translate(Languages.L.Pepper);
            radioButtonSaltGen.Text = Languages.Translate(Languages.L.GenerateSalt); //hehe funny web number
            radioButtonPepperGen.Text = Languages.Translate(Languages.L.GeneratePepper);
            labelLenghtSalt.Text = Languages.Translate(Languages.L.LenghtOfSalt);
            labelLenghtPepper.Text = Languages.Translate(Languages.L.LenghtOfPepper);
            radioButtonSaltOwn.Text = Languages.Translate(Languages.L.IncludeOwnSalt);
            radioButtonPepperOwn.Text = Languages.Translate(Languages.L.IncludeOwnPepper);
            labelID.Text = Languages.Translate(Languages.L.IdOfHash);
            buttonGenerate.Text = Languages.Translate(Languages.L.Generate);
            #endregion
            textBoxSalt.Enabled = false;
            textBoxPepper.Enabled = false;
        }


        /// <summary>
        /// Generates random hashID
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBoxGenerate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            if (textBoxHashID.Text != "")
            {
                if (CheckHashID(textBoxHashID.Text))
                {
                    DialogResult = DialogResult.OK;
                }                
            }
            else
            {

                if (MessageBox.Show(Languages.Translate(Languages.L.IfYouDontSetHashidSaltNorPepperWillBeSavedDoYouWishToContinue), Languages.Translate(Languages.L.Question), MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    DialogResult = DialogResult.OK;
                }
            }            
        }

        /// <summary>
        /// Gets Salt and Pepper Information
        /// </summary>
        /// <param name="generateSalt"></param>
        /// <param name="lenghtSalt"></param>
        /// <param name="ownSalt"></param>
        /// <param name="generatePepper"></param>
        /// <param name="lenghtPepper"></param>
        /// <param name="ownPepper"></param>
        /// <param name="hashID"></param>
        public void GetSaltPepperInformation(out bool generateSalt,  out int lenghtSalt, out string ownSalt, out bool generatePepper, out int lenghtPepper, out string ownPepper, out string hashID)
        {
            generateSalt = false;
            lenghtSalt = 0;
            ownSalt = "";
            generatePepper = false;
            lenghtPepper = 0;
            ownPepper = "";
            //salt
            if (groupBoxSalt.Enabled)
            {
                generateSalt = radioButtonSaltGen.Checked;
                if (generateSalt)
                {
                    int.TryParse(textBoxSaltLenght.Text, out lenghtSalt); //Already validated when the dialog was confirmed
                    ownSalt = null;
                }
                else
                {
                    lenghtSalt = 0;
                    ownSalt = textBoxSalt.Text;
                    //Console.WriteLine("SaltAndPepperQuestion Form SALT: " + ownSalt);
                }
            }
            if (groupBoxPepper.Enabled)
            {
                //pepper
                generatePepper = radioButtonPepperGen.Checked;
                if (generatePepper)
                {
                    int.TryParse(textBoxPepperLenght.Text, out lenghtPepper); //Already validated when the dialog was confirmed
                    ownPepper = null;
                }
                else
                {
                    lenghtPepper = 0;
                    ownPepper = textBoxPepper.Text;
                    //Console.WriteLine("SaltAndPepperQuestion Form Pepper: " + ownPepper);
                }
            }
            //hashID
            hashID = textBoxHashID.Text;            
        }
   
        #region HashID
        /// <summary>
        /// Max length of generated salt/pepper
        /// </summary>
        private const int MaxGeneratedLenght = 1000;

        /// <summary>
        /// Checks lengths of generated salt/pepper and the hashID (it is used as a file name and in nameTable.txt)
        /// </summary>
        /// <returns>True if everything is fine, otherwise shows a warning</returns>
        private bool ValidateInput()
        {
            bool valid = true;
            if (groupBoxSalt.Enabled && radioButtonSaltGen.Checked)
            {
                if (!int.TryParse(textBoxSaltLenght.Text, out int saltLenght) || saltLenght <= 0 || saltLenght > MaxGeneratedLenght) valid = false;
            }
            if (groupBoxPepper.Enabled && radioButtonPepperGen.Checked)
            {
                if (!int.TryParse(textBoxPepperLenght.Text, out int pepperLenght) || pepperLenght <= 0 || pepperLenght > MaxGeneratedLenght) valid = false;
            }
            string hashID = textBoxHashID.Text;
            if (hashID.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || hashID.Contains("==") || hashID == "null") valid = false; //"null" means no hashID in nameTable.txt
            if (!valid)
            {
                MessageBox.Show(Languages.Translate(Languages.L.PleaseEnterValidValues), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return valid;
        }

        /// <summary>
        /// Trying to find a name for a hash that isnt already used
        /// </summary>
        /// <returns></returns>
        private string SetHashID()
        {
            string name = "automaticallyGeneratedHashID";
            int index = 1;
            while (true)
            {
                string path = Path.Combine(Settings.DirectoryToHashData, name + index + ".txt");
                if (!File.Exists(path))
                {
                    return name + index.ToString();
                }
                index++;
            }
        }

        /// <summary>
        /// Sets hash ID from the file
        /// </summary>
        /// <param name="name">Name of the file</param>
        /// <returns></returns>
        private string SetHashID(string name)
        {
            //check if file exists
            string path = Path.Combine(Settings.DirectoryToHashData, name + ".txt");
            if (!File.Exists(path))
            {
                return name;
            }
            //automatically generate with index
            int index = 1;
            while (true)
            {
                path = Path.Combine(Settings.DirectoryToHashData, name + index + ".txt");
                if (!File.Exists(path))
                {
                    return name + index.ToString();
                }
                index++;
            }
        }

        /// <summary>
        /// Checks if hashID exists
        /// </summary>
        /// <param name="hashID"></param>
        /// <returns></returns>
        private bool CheckHashID(string hashID)
        {
            string path = Path.Combine(Settings.DirectoryToHashData, hashID + ".txt");
            if (File.Exists(path))
            {                
                //The old file is overwritten later, when the new salt is saved. Deleting it here would lose it even if the dialog is cancelled afterwards
                return MessageBox.Show(Languages.Translate(Languages.L.DoYouReallyWantToOverrideAnotherHashIdYouCouldLoseData), Languages.Translate(Languages.L.Warning), MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK;
            }
            else return true;
        }
        #endregion

        #region RadioButtonsControls
        private void radioButtonPepperGen_CheckedChanged(object sender, EventArgs e)
        {
            PepperRadioButtonCheck();
        }

        private void radioButtonPepperOwn_CheckedChanged(object sender, EventArgs e)
        {
            PepperRadioButtonCheck();
        }


        //Salt
        private void radioButtonSaltGen_CheckedChanged(object sender, EventArgs e)
        {
            SaltRadioButtonCheck();
        }

        private void radioButtonSaltOwn_CheckedChanged(object sender, EventArgs e)
        {
            SaltRadioButtonCheck();
        }

        private void SaltRadioButtonCheck()
        {
            if (radioButtonSaltGen.Checked) //Generate Salt
            {
                textBoxSaltLenght.Enabled = true;
                textBoxSalt.Enabled = false;
            }
            else //Include own Salt
            {
                textBoxSaltLenght.Enabled = false;
                textBoxSalt.Enabled = true;
            }
        }

        private void PepperRadioButtonCheck()
        {
            if (radioButtonPepperGen.Checked) //Generate Salt
            {
                textBoxPepperLenght.Enabled = true;
                textBoxPepper.Enabled = false;
            }
            else //Include own Salt
            {
                textBoxPepperLenght.Enabled = false;
                textBoxPepper.Enabled = true;
            }
        }
        #endregion
    }
}
