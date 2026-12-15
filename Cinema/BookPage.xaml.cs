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
    /// Interaction logic for BookPage.xaml
    /// </summary>
    public partial class BookPage : Page
    {
        public BookPage()
        {
            InitializeComponent();
            ScreeningsListBox.ItemsSource = App.Cinema1.Screenings;
            ScreeningStack.Visibility = Visibility.Visible;
            DetailsStack.Visibility = Visibility.Collapsed;
            SeatSelStack.Visibility = Visibility.Collapsed;
            BookingConformationStack.Visibility = Visibility.Collapsed;
        }

        private void ContinueScreening_Click(object sender, RoutedEventArgs e)
        {
            

            if(ScreeningsListBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Must select a screening to continue",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            else
            {
                ScreeningStack.Visibility = Visibility.Collapsed;
                DetailsStack.Visibility = Visibility.Visible;
                GroupSizeSelection.Items.Clear();

                Screening selectedScreening = ScreeningsListBox.SelectedItem as Screening;
                int groupSize = 0;

                for (int i = 0; i < selectedScreening.Screen.Cols; i++)
                {
                    groupSize++;

                    GroupSizeSelection.Items.Add(groupSize);
                }
                GroupSizeSelection.SelectedIndex = 0;
            }
        }

        private void ContinueDetails_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(BookingNameTextbox.Text))
            {
                MessageBox.Show(
                    "Must type a name to continue",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            else
            {
                DetailsStack.Visibility= Visibility.Collapsed;
                SeatSelStack.Visibility = Visibility.Visible;
                Screening selectedScreening = ScreeningsListBox.SelectedItem as Screening;
                SeatSelMap.Text = selectedScreening.ShowSeats();

                for (int i = 0; i < selectedScreening.Screen.Rows; i++)
                {
                    RowSelection.Items.Add((char)('A' + i));
                }

                for (int i = 0; i < selectedScreening.Screen.Cols; i++)
                {
                    SeatSelection.Items.Add(i + 1);
                }
            }
        }

        private void ContinueSeatSel_Click(object sender, RoutedEventArgs e)
        {
            if (RowSelection == null || SeatSelection == null)
            {
                MessageBox.Show(
                    "Must type a name to continue",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            else
            {
                SeatSelStack.Visibility= Visibility.Collapsed;
                BookingConformationStack.Visibility= Visibility.Visible;
                BookingConformationText.Text = App.Cinema1.CreateBooking(ScreeningsListBox.SelectedItem as Screening, BookingNameTextbox.Text, (int)GroupSizeSelection.SelectedItem, (char)RowSelection.SelectedItem, (int)SeatSelection.SelectedItem);
                if (BookingConformationText.Text == "Not enough seats in row for size of your group" || BookingConformationText.Text == "One or more of these seats are already booked")
                {
                    BookingConformationStack.Visibility = Visibility.Collapsed;
                    SeatSelStack.Visibility = Visibility.Visible;
                    MessageBox.Show(
                        BookingConformationText.Text,
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void ContinueConfirmation_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Home());
        }

        private void BackDetails_Click(object sender, RoutedEventArgs e)
        {
            DetailsStack.Visibility= Visibility.Collapsed;
            ScreeningStack.Visibility= Visibility.Visible;
        }

        private void BackSeatSel_Click(object sender, RoutedEventArgs e)
        {
            SeatSelStack.Visibility = Visibility.Collapsed;
            DetailsStack.Visibility = Visibility.Visible;
        }  
    }
}
