using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniComplainManagement.Forms;
using UniComplainManagement.Forms.Student;

namespace UniComplainManagement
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
            
            if (DBConnection.TestConnection())
            {
                MessageBox.Show("Database Connected Successfully!");
            }
            Application.Run(new SplashScreen());
        }
    }
}
