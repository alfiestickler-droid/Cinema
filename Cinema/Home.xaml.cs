using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Cinema
{
    /// <summary>
    /// Interaction logic for Home.xaml
    /// </summary>
    public partial class Home : Page
    {
        

        public Home()
        {
            InitializeComponent();
            CinemaWelcomeText.Text = $"Welcome to {App.Cinema1.Name}";

            TimeOnly currentTime = TimeOnly.FromDateTime(DateTime.Now);

            Screening nextScreening = App.Cinema1.Screenings
                                      .Where(x => x.Time > currentTime)
                                      .OrderBy(x => x.Time)
                                      .FirstOrDefault();

            NextScreeningText.Text = nextScreening.ToString();
        }
    }
}
