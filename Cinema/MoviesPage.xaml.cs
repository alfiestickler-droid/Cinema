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
    /// Interaction logic for MoviesPage.xaml
    /// </summary>
    public partial class MoviesPage : Page
    {
        public MoviesPage()
        {
            InitializeComponent();
            listOfMovies.Text = App.Cinema1.GetMovies();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                listOfMovies.Text = App.Cinema1.GetMovies();
            }
            else if (SearchByCombo.SelectedIndex == 0)
            {
                listOfMovies.Text = App.Cinema1.SearchMoviesTitle(SearchTextBox.Text);
            }
            else if (SearchByCombo.SelectedIndex == 1)
            {
                listOfMovies.Text = App.Cinema1.SearchMoviesGenre(SearchTextBox.Text);
            }
            else if(SearchByCombo.SelectedIndex == 2)
            {
                listOfMovies.Text = App.Cinema1.SearchMoviesAgeRating(SearchTextBox.Text);
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            listOfMovies.Text = App.Cinema1.GetMovies();
        }
    }
}
