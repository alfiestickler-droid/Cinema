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
            RemoveScreenStack.Visibility = Visibility.Collapsed;
            RemoveScreenConfirmationStack.Visibility = Visibility.Collapsed;
            RemoveScreenTitle.Visibility = Visibility.Collapsed;
            AddScreeningStack.Visibility = Visibility.Collapsed;
            AddScreeningConfirmationStack.Visibility = Visibility.Collapsed;
            AddScreeningTitle.Visibility = Visibility.Collapsed;
            RemoveScreeningStack.Visibility = Visibility.Collapsed;
            RemoveScreeningConfirmationStack.Visibility = Visibility.Collapsed;
            RemoveScreeningTitle.Visibility = Visibility.Collapsed;
            RevenueStack.Visibility = Visibility.Collapsed;
            RevenueTitle.Visibility = Visibility.Collapsed;
            CinemaOptionsStack.Visibility = Visibility.Collapsed;
            CinemaOptionsTitle.Visibility = Visibility.Collapsed;
        }

        private void CheckPassword_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordTextbox.Password.Trim() == App.password)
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
            RemoveScreenStack.Visibility = Visibility.Collapsed;
            RemoveScreenConfirmationStack.Visibility = Visibility.Collapsed;
            RemoveScreenTitle.Visibility = Visibility.Collapsed;
            AddScreeningStack.Visibility = Visibility.Collapsed;
            AddScreeningConfirmationStack.Visibility = Visibility.Collapsed;
            AddScreeningTitle.Visibility = Visibility.Collapsed;
            RemoveScreeningStack.Visibility = Visibility.Collapsed;
            RemoveScreeningConfirmationStack.Visibility = Visibility.Collapsed;
            RemoveScreeningTitle.Visibility = Visibility.Collapsed;
            RevenueStack.Visibility = Visibility.Collapsed;
            RevenueTitle.Visibility = Visibility.Collapsed;
            CinemaOptionsStack.Visibility = Visibility.Collapsed;
            CinemaOptionsTitle.Visibility = Visibility.Collapsed;
        }

        private void ConfirmAddMovie_Click(object sender, RoutedEventArgs e)
        {
            bool durationIntCorrect = int.TryParse(AddMovieDurationTextbox.Text, out int durationInt);

            if(string.IsNullOrWhiteSpace(AddMovieTitleTextbox.Text) || string.IsNullOrWhiteSpace(AddMovieGenreTextbox.Text) ||
                string.IsNullOrWhiteSpace(AddMovieDurationTextbox.Text) || !durationIntCorrect || AddMovieAgeRatingCombo.SelectedItem == null)
            {
                MessageBox.Show(
                    "All inputs must be filled correctly",
                    "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {

                BookingConformationText.Text = App.Cinema1.AddMovie(AddMovieTitleTextbox.Text, AddMovieGenreTextbox.Text, durationInt, AddMovieAgeRatingCombo.Text);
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

        private void ConfirmRemoveScreen_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfScreens.SelectedIndex == null)
            {
                MessageBox.Show(
                    "Must Select a Screen",
                    "Error",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else
            {
                RemoveScreenStack.Visibility = Visibility.Collapsed;
                RemoveScreenConfirmationStack.Visibility = Visibility.Visible;
                RemoveScreenConformationText.Text = App.Cinema1.RemoveScreen(ListOfScreens.SelectedItem as CinemaScreen);
            }
        }

        private void ConfirmAddScreening_Click(object sender, RoutedEventArgs e)
        {
            bool timeCorrect = TimeOnly.TryParse(AddScreeningTimeTextbox.Text, out TimeOnly time);

            if(!timeCorrect || AddScreeningMovieCombo == null || AddScreeningScreenCombo == null)
            {
                MessageBox.Show(
                   "All inputs must be filled correctly",
                   "Error",
                   MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                AddScreeningStack.Visibility = Visibility.Collapsed;
                AddScreeningConfirmationStack.Visibility = Visibility.Visible;

                AddScreeningConformationText.Text = App.Cinema1.AddScreening(AddScreeningMovieCombo.SelectedItem as Movie, AddScreeningScreenCombo.SelectedItem as CinemaScreen, time);
            }
        }

        private void ConfirmRemoveScreening_Click(object sender, RoutedEventArgs e)
        {
            if (ListOfScreenings.SelectedIndex == null)
            {
                MessageBox.Show(
                    "Must Select a Screening",
                    "Error",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else
            {
                RemoveScreeningStack.Visibility = Visibility.Collapsed;
                RemoveScreeningConfirmationStack.Visibility = Visibility.Visible;
                RemoveScreeningConformationText.Text = App.Cinema1.RemoveScreening(ListOfScreenings.SelectedItem as Screening);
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
            ListOfScreens.ItemsSource = App.Cinema1.Screens;
            RemoveScreenStack.Visibility = Visibility.Visible;
            OptionsStack.Visibility= Visibility.Collapsed;
            RemoveScreenTitle.Visibility= Visibility.Visible;
        }

        private void AddScreening_Click(object sender, RoutedEventArgs e)
        {
            AddScreeningMovieCombo.ItemsSource = App.Cinema1.Movies;
            AddScreeningScreenCombo.ItemsSource = App.Cinema1.Screens;
            AddScreeningStack.Visibility = Visibility.Visible;
            AddScreeningTitle.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
        }

        private void RemoveScreening_Click(object sender, RoutedEventArgs e)
        {
            ListOfScreenings.ItemsSource = App.Cinema1.Screenings;
            RemoveScreeningStack.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
            RemoveScreeningTitle.Visibility = Visibility.Visible;
        }

        private void RevenueReport_Click(object sender, RoutedEventArgs e)
        {
            RevenueText.Text = App.Cinema1.GetRevenueReport();
            RevenueStack.Visibility = Visibility.Visible;
            RevenueTitle.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
        }

        private void CinemaOptions_Click(object sender, RoutedEventArgs e)
        {
            CinemaOptionsStack.Visibility = Visibility.Visible;
            CinemaOptionsTitle.Visibility = Visibility.Visible;
            OptionsStack.Visibility = Visibility.Collapsed;
        }

        private void ConfirmCinemaName_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ChangeCinemaName.Text))
            {
                MessageBox.Show("Must type a name",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Exclamation);
            }
            else
            {
                App.Cinema1.Name = ChangeCinemaName.Text;

                MessageBox.Show($"Cinema Name Changed to {ChangeCinemaName.Text}",
                    "",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                ChangeCinemaName.Clear();
            }
        }

        private void ConfirmPassword_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ChangeAdminPassword.Text))
            {
                MessageBox.Show("Must type a new password",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Exclamation);


            }
            else
            {
                App.password = ChangeAdminPassword.Text;

                MessageBox.Show("Password Changed",
                    "",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                ChangeAdminPassword.Clear();
            }
        }
    }
}
