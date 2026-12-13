using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HashTester
{
    internal static class Program
    {
        /// <summary>
        /// Hlavní vstupní bod aplikace.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Global handlers, so an unhandled exception shows a message instead of the default .NET dialog / silent exit
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ShowUnhandledException(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowUnhandledException(e.ExceptionObject as Exception);
            Application.Run(new Form1());
        }

        /// <summary>
        /// Tells the user about an exception nobody handled
        /// </summary>
        private static void ShowUnhandledException(Exception ex)
        {
            try
            {
                Console.WriteLine("!UNHANDLED EXCEPTION! " + ex);
                string text = Languages.TranslateOrDefault("AnUnexpectedErrorOccurred", "An unexpected error occurred.");
                if (ex != null) text += Environment.NewLine + ex.Message;
                MessageBox.Show(text, Languages.Translate(Languages.L.Error), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                //The error handler must never throw
            }
        }
    }
}
