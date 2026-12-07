using System;
using System.Windows.Forms;
using RepetitionNumberInMatrix;

namespace _002_Matrix_Number_Frequency_Game
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMatrixNumberFrequencyGame());
        }
    }
}
