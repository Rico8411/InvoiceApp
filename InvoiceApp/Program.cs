using System;
using System.Windows.Forms;
namespace InvoiceApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                }
                using (FrmMainMenu main = new FrmMainMenu())
                {
                    DialogResult result = main.ShowDialog();
                    if (result != DialogResult.Retry) break; // Retry is used only for explicit logout.
                }
            }
        }
    }
}
