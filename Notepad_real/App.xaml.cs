using System.Configuration;
using System.Data;
using System.Windows;

namespace Notepad_real
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            if (e.Args.Length > 0)
            {
                string filePath = e.Args[0]; 
                string[] parts = filePath.Split('\\');
                string hledam = ".txt";
                foreach(string part in parts) // najit nazev file
                {
                    if(part.Contains(hledam))
                    {
                        MainWindow mainWindow = new MainWindow(filePath,part);
                        mainWindow.Show();
                    }
                }
            } else
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
            }
                base.OnStartup(e);
        }
       // toto smazáno z App.xaml: StartupUri="MainWindow.xaml">




    }

}
