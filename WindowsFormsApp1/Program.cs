using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Създаваме и показваме формата за играчите
            PlayersForm playersForm = new PlayersForm();
            playersForm.Show(); // .Show() я отваря, но не блокира кода надолу

            // 2. Стартираме главната форма (за клубовете)
            // Когато затвориш Form1, цялата програма ще спре (и PlayersForm ще се затвори).
            Application.Run(new Form1());
        }
    }
}