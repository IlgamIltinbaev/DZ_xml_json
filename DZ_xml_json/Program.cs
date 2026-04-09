using System;
using System.Windows.Forms;
namespace DZ_xml_json
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.Run(new MainMenu());
        }
    }
}
