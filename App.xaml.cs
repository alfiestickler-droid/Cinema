using System.Configuration;
using System.Data;
using System.Windows;

namespace Cinema
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static FullCinema Cinema1 {  get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Cinema1 = new FullCinema("Cinema1");
        }
    }

}
