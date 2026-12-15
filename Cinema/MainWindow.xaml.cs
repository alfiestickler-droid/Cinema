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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Home());
        }

        private void homePage_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Home());
        }

        private void MovieListPage_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MoviesPage());
        }

        private void SchedulePage_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SchedulePage());
        }

        private void BookPage_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BookPage());
        }

        private void CancelPage_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CancelPage());
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate (new AdminPage());
        }
    }

   
}