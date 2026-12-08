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

namespace MovieDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private int selectedMovieId;
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                dgMovies.ItemsSource = Database.GetMovies();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Nem sikerült kapcsolódni az adatbázishoz\n"+ ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void dgMovies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgMovies.SelectedItem is Movie film)
            {
                selectedMovieId = film.Id;

                tbTitle.Text = film.Title;
                tbGenre.Text = film.Genre;
                tbYear.Text = film.Year.ToString();
                tbRating.Text = film.Rating.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(dgMovies.SelectedItem is Movie film)
            {
                if(string.IsNullOrWhiteSpace(tbTitle.Text) || string.IsNullOrWhiteSpace(tbGenre.Text) ||string.IsNullOrWhiteSpace(tbRating.Text) || string.IsNullOrWhiteSpace(tbYear.Text))
                {
                    MessageBox.Show("Minden mező kitöltése kötelező", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    return;
                }
                else if(!int.TryParse(tbYear.Text, out int year))
                {
                    MessageBox.Show("Megjelenés éve csak szám lehet", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    return;
                }
                else if (!double.TryParse(tbRating.Text, out double rating))
                {
                    MessageBox.Show("Értékelés csak szám lehet", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    return;
                }
                else
                {
                    try
                    {
                        Database.UpdateMovie(selectedMovieId, tbTitle.Text, tbGenre.Text, year, rating);
                        dgMovies.ItemsSource = Database.GetMovies();
                        MessageBox.Show("Sikeres módosítás", "Siker", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("Hiba történt a módosítás során\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    tbGenre.Clear();
                    tbRating.Clear();
                    tbTitle.Clear();
                    tbYear.Clear();
                }
            }
            else
            {
                MessageBox.Show("Előszőr válasszon ki filmet", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}