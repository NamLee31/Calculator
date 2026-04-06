using System.Configuration;
using System.Data;
using System.Windows;
using App1.Views;
using App1.ViewModels;

namespace App1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            MainView mv = new MainView();
            mv.DataContext = new MainViewModels();
            mv.Show();
            base.OnStartup(e);
        }
       
    }

}
