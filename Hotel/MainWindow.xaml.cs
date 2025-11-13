using Hotel.Models;
using Hotel.Pages;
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

namespace Hotel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        HotelDbContext _db = new HotelDbContext();
        public MainWindow()
        {
            InitializeComponent();

            // После инициализации интерфейса сразу загружаем страницу "Главная"
            // и передаём в неё контекст базы данных
           // MainFrame.Navigate(new Pages.HomePage(_db));
        }

        // ===== Обработчики кнопок меню =====

        // Кнопка "Главная" — открывает страницу с общей статистикой (HomePage)
        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
           // MainFrame.Navigate(new Pages.HomePage(database));
        }

        // Кнопка "Врачи" — открывает страницу со списком врачей (DoctorsPage)
        private void BtnRoom_Click(object sender, RoutedEventArgs e)
        {
         //   MainFrame.Navigate(new Pages.DoctorsPage(database));
        }

        // Кнопка "Пациенты" — открывает страницу пациентов
        // (пока закомментировано, чтобы не вызывало ошибок, если страницы нет)
        private void BtnClient_Click(object sender, RoutedEventArgs e)
        {
            // MainFrame.Navigate(new Pages.PatientsPage(database));
        }

        // Кнопка "Приёмы" — открывает страницу управления приёмами (AppointmentsPage)
        private void BtnBooking_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.BookingsPage(_db));
        }

        // Кнопка "Выход" — завершает работу программы
        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            // Спрашиваем подтверждение у пользователя
            if (MessageBox.Show("Выйти из программы?", "Выход",
                                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Если пользователь подтвердил — закрываем приложение
                Application.Current.Shutdown();
            }
        }


    }
}