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

            // 1. Създаваме и показваме формата за Играчи
            PlayersForm playersForm = new PlayersForm();
            playersForm.Show();

            // 2. Създаваме и показваме формата за Трансфери
            TransfersForm transfersForm = new TransfersForm();
            transfersForm.Show();

            // 3. Стартираме програмата официално с формата за Клубове (горе вляво)
            Application.Run(new Form1());
        }
    }
}   