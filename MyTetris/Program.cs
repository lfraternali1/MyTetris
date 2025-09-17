using System;
using System.Windows.Forms;

namespace MyTetris
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Controller.Controller gameController = new Controller.Controller();
            gameController.InizioGioco();
        }
    }
}
