using System;
using System.Windows.Forms;

namespace StudentRegistryApp
{
    /// <summary>
    /// Точка на вход – стартира главната форма.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Стандартна инициализация на WinForms приложения
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Стартиране на главната форма
            Application.Run(new MainForm());
        }
    }
}
