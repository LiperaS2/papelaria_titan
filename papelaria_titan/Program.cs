
using System;
using System.Windows.Forms;
using papelaria_titan.Forms;

namespace papelaria_titan
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia a tela de login
            Application.Run(new FrmLogin());
        }
    }
}
