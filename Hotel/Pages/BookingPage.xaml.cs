using Hotel.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Hotel.Pages
{
    public partial class BookingsPage : Page
    {
        HotelDbContext _db;
        public ObservableCollection<Booking> bookings { get; set; }

        public BookingsPage(HotelDbContext db)
        {
            InitializeComponent();




            _db = db;

            _db.Bookings
                .Include(b => b.Client)
                .Include(b => b.Room)
                .Load();

            bookings = _db.Bookings.Local.ToObservableCollection();


            BookingsGrid.ItemsSource = bookings;

            RoomBox.ItemsSource = _db.Rooms.ToList();
            ClientBox.ItemsSource = _db.Clients.ToList();

        }

       

        private void BookingsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BookingsGrid.SelectedItem is Booking b)         
                DataContext = b;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Booking b = new Booking();
            AddBookingWindow w = new AddBookingWindow(_db) { DataContext = b};
            w.RoomBox.ItemsSource = _db.Rooms.ToList();
            w.ClientBox.ItemsSource = _db.Clients.ToList();

            if (w.ShowDialog() == true)
            {
                bookings.Add(b);
            }
           
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {

            _db.SaveChanges();

        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (BookingsGrid.SelectedItem is Booking b)
                bookings.Remove(b);
        }
    }
}
