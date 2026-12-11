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
            AddMovieConfirmationStack.Visibility = Visibility.Collapsed;
            AddMovieTitle.Visibility = Visibility.Collapsed;
            RemoveMovieStack.Visibility = Visibility.Collapsed;
            RemoveMovieConfirmationStack.Visibility = Visibility.Collapsed;
            RemoveMovieTitle.Visibility = Visibility.Collapsed;
            AddScreenStack.Visibility = Visibility.Collapsed;
            AddScreenConfirmationStack.Visibility = Visibility.Collapsed;
            AddScreenTitle.Visibility = Visibility.Collapsed;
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
            AddMovieConfirmationStack.Visibility = Visibility.Collapsed;
            AddMovieTitle.Visibility = Visibility.Collapsed;
            RemoveMovieStack.Visibility = Visibility.Collapsed;
            RemoveMovieConfirmationStack.Visibility = Visibility.Collapsed;
            RemoveMovieTitle.Visibility= Visibility.Collapsed;
            AddScreenStack.Visibility = Visibility.Collapsed;
            AddScreenConfirmationStack.Visibility = Visibility.Collapsed;
            AddScreenTitle.Visibility = Visibility.Collapsed;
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
            else //TODO age rating not coming up on new movie
            {
                BookingConformationText.Text = App.Cinema1.AddMovie(AddMovieTitleTextbox.Text, AddMovieGenreTextbox.Text, durationInt, AddMovieAgeRatingCombo.SelectedItem as string);
                AddMovieConfirmationStack.Visibility = Visibility.Visible;
                AddMovieStack.Visibility= Visibility.Collapsed;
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

        private void ConfirmAddScreen_Click(object sender, RoutedEventArgs e)
        {

            bool rowsIntCorrect = int.TryParse(AddMovieDurationTextbox.Text, out int rowsInt);
            bool colIntCorrect = int.TryParse(AddMovieDurationTextbox.Text, out int colInt);

            if(!rowsIntCorrect || !colIntCorrect || string.IsNullOrWhiteSpace(AddScreenTitleTextbox.Text))
            {
                MessageBox.Show(
                   "All inputs must be filled correctly",
                   "Error",
                   MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                AddScreenStack.Visibility = Visibility.Collapsed;
                AddScreenConfirmationStack.Visibility = Visibility.Visible;
                AddScreenConformationText.Text = App.Cinema1.AddScreen(AddScreenTitleTextbox.Text, rowsInt, colInt);
            }
            
        }

        private void AddMovie_Click(object sender, RoutedEventArgs e)
        {
            AddMovieStack.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
            AddMovieTitle.Visibility = Visibility.Visible;
        }

        private void RemoveMovie_Click(object sender, RoutedEventArgs e)
        {
            ListOfMovies.ItemsSource = App.Cinema1.Movies;
            RemoveMovieStack.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
            RemoveMovieTitle.Visibility = Visibility.Visible;
        }

        private void AddScreen_Click(object sender, RoutedEventArgs e)
        {
            AddScreenStack.Visibility = Visibility.Visible;
            AddScreenTitle.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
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
