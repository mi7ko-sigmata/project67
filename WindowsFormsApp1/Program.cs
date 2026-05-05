using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // СТАРТИРАМЕ САМО МЕНЮТО
            // От него потребителят ще си отваря останалите 4 форми
            Application.Run(new MainMenuForm());
        }
    }
}