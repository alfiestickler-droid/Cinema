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
    /// Interaction logic for SchedulePage.xaml
    /// </summary>
    public partial class SchedulePage : Page
    {
        public SchedulePage()
        {
            InitializeComponent();
            ScreeningsListBox.ItemsSource = App.Cinema1.Screenings;
            ScreeningsListStack.Visibility = Visibility.Visible;
            SeatingMapStack.Visibility = Visibility.Collapsed;
        }

        private void ContinueScreening_Click(object sender, RoutedEventArgs e)
        {

            Screening selectedScreening = ScreeningsListBox.SelectedItem as Screening;

            if(selectedScreening == null)
            {
                MessageBox.Show(
                    "Must Select a Screening",
                    "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                SeatingMapStack.Visibility = Visibility.Visible;
                ScreeningsListStack.Visibility = Visibility.Collapsed;
                SeatSelMap.Text = selectedScreening.ShowSeats();
            }
            
        }

        private void BackSeatSel_Click(object sender, RoutedEventArgs e)
        {
            ScreeningsListStack.Visibility= Visibility.Visible;
            SeatingMapStack.Visibility= Visibility.Collapsed;
        }
    }
}
