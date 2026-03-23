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

namespace MovieApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Movies> movies = [];
        public MainWindow()
        {
            InitializeComponent();
            movies = DataBase.LoadAllMovies();
            LoadMovies();
        }

        private void LoadMovies()
        {
            dataGrid.ItemsSource = movies;
        }

        private void delButton_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem == null)
            {
                MessageBox.Show("A törléshez ki kell választani egy filmet!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Movies selectedMovie = (Movies)dataGrid.SelectedItem;

            var result = MessageBox.Show($"Biztosan törölni szeretné törölni?", "Megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                bool success = DataBase.DeleteMovie(selectedMovie.Id);

                if (success)
                {
                    movies.Remove(selectedMovie);
                    dataGrid.Items.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void oscarButton_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem == null)
            {
                MessageBox.Show("Az Oszkár nyertes módosításához ki kell választani egy filmet!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Movies selectedMovie = (Movies)dataGrid.SelectedItem;

            try
            {
                DataBase.UpdateOscarMovie(selectedMovie.Id);
                movies = DataBase.LoadAllMovies();
                dataGrid.ItemsSource = movies;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba módosítás közben: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}