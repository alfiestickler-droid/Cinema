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
    /// Interaction logic for AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            PasswordStack.Visibility = Visibility.Visible;
            AdminMenuButton.Visibility = Visibility.Collapsed;
            OptionsStack.Visibility = Visibility.Collapsed;
            AddMovieStack.Visibility = Visibility.Collapsed;
            RemoveMovieStack.Visibility = Visibility.Collapsed;
        }

        private void CheckPassword_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordTextbox.Text.Trim() == "Password1")
            {
                PasswordStack.Visibility = Visibility.Collapsed;
                OptionsStack.Visibility = Visibility.Visible;
                AdminMenuButton.Visibility = Visibility.Visible;
            }
            else
            {
                MessageBox.Show(
                    "Password Incorrect",
                    "Access Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Exclamation);
            }
        }

        private void AdminMenu_Click(object sender, RoutedEventArgs e)
        {
            OptionsStack.Visibility = Visibility.Visible;
            AddMovieStack.Visibility = Visibility.Collapsed;
        }

        private void ConfirmAddMovie_Click(object sender, RoutedEventArgs e)
        {
            bool durationIntCorrect = int.TryParse(AddMovieDurationTextbox.Text, out int durationInt);

            if(string.IsNullOrWhiteSpace(AddMovieTitleTextbox.Text) || string.IsNullOrWhiteSpace(AddMovieGenreTextbox.Text) ||
                string.IsNullOrWhiteSpace(AddMovieDurationTextbox.Text) || !durationIntCorrect || AddMovieAgeRatingCombo.SelectedIndex == null)
            {
                MessageBox.Show(
                    "All inputs must be filled correctly",
                    "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                BookingConformationText.Text = App.Cinema1.AddMovie(AddMovieTitleTextbox.Text, AddMovieGenreTextbox.Text, durationInt, (string)AddMovieAgeRatingCombo.SelectedItem);
            }
        }

        private void ConfirmRemoveMovie_Click(object sender, RoutedEventArgs e)
        {
            if(ListOfMovies.SelectedIndex == null)
            {
                MessageBox.Show(
                    "Must Select a movie",
                    "Error",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else
            {
                RemoveMovieStack.Visibility = Visibility.Collapsed;
                RemoveMovieConfirmationStack.Visibility = Visibility.Visible;
                RemoveMovieConformationText.Text = App.Cinema1.RemoveMovie(ListOfMovies.SelectedItem as Movie);
            }
        }

        private void AddMovie_Click(object sender, RoutedEventArgs e)
        {
            AddMovieStack.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
        }

        private void RemoveMovie_Click(object sender, RoutedEventArgs e)
        {
            ListOfMovies.ItemsSource = App.Cinema1.Movies;
            RemoveMovieStack.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
        }

        private void AddScreen_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemoveScreen_Click(object sender, RoutedEventArgs e)
        {

        }

        private void AddScreening_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemoveScreening_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RevenueReport_Click(object sender, RoutedEventArgs e)
        {

        }

        
    }
}
