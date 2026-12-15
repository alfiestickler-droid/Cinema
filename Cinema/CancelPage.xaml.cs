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
    /// Interaction logic for CancelPage.xaml
    /// </summary>
    public partial class CancelPage : Page
    {
        public CancelPage()
        {
            InitializeComponent();
            EnterNameStack.Visibility = Visibility.Visible;
            CancelIDStack.Visibility = Visibility.Collapsed;
            CancelConformationStack.Visibility = Visibility.Collapsed;
        }

        private void ContinueCancel_Click(object sender, RoutedEventArgs e)
        {
            int sameNameCount = 0;
            foreach (Booking booking in App.Cinema1.Bookings)
            {
                if (booking.IsCancelled)
                {
                    continue;
                }
                else
                {
                    if (booking.CustomerName.ToLower().Trim() == CancelNameTextbox.Text.ToLower().Trim())
                    {
                        sameNameCount++;
                    }
                }

            }

            if (sameNameCount <= 0)
            {
                MessageBox.Show(
                        "No booking with that name found",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
            }
            else if (sameNameCount == 1)
            {
                Booking? cancelBooking = App.Cinema1.Bookings
                                         .FirstOrDefault(bookingName => !bookingName.IsCancelled && bookingName.CustomerName.Trim().Equals(
                                             CancelNameTextbox.Text.Trim(),
                                             StringComparison.OrdinalIgnoreCase));


                EnterNameStack.Visibility = Visibility.Collapsed;
                CancelConformationStack.Visibility = Visibility.Visible;
                CancelConformationText.Text =  cancelBooking.ScreeningDetails.CancelBooking(cancelBooking);
            }
            else
            {
                EnterNameStack.Visibility = Visibility.Collapsed;
                CancelIDStack.Visibility = Visibility.Visible;
                
            }
        }

        private void ContinueCancelID_Click(object sender, RoutedEventArgs e)
        {
            Guid userCancelIDGuid = StringToGuid(CancelIDTextbox.Text.Trim());

            Booking? cancelBooking = App.Cinema1.Bookings
                                     .FirstOrDefault(bookingID => bookingID.ID == userCancelIDGuid);

            if (cancelBooking == null)
            {
                MessageBox.Show(
                    "Could not find booking",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            else
            {
                CancelIDStack.Visibility = Visibility.Collapsed;
                CancelConformationStack.Visibility = Visibility.Visible;
                CancelConformationText.Text = cancelBooking.ScreeningDetails.CancelBooking(cancelBooking);
            }
        }

        Guid StringToGuid(string input)
        {
            input = input.Trim();
            bool inputValid = Guid.TryParse(input, out Guid inputGuid);
            if (!inputValid)
            {
                MessageBox.Show(
                       "Enter a valid ID",
                       "Error",
                       MessageBoxButton.OK,
                       MessageBoxImage.Error);
            }

            return inputGuid;
        }

        private void ContinueConfirmation_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Home());
        }
    }
}
