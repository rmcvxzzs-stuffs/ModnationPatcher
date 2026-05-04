using System;
using System.Windows.Forms;

namespace ModnationPatcher
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Initializes high DPI settings and default fonts for modern Windows
            ApplicationConfiguration.Initialize();

            // Starts the application and opens your patching window
            Application.Run(new Main());
        }
    }
}