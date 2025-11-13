using Hotel.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace Hotel.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddBookingWindow.xaml
    /// </summary>
    public partial class AddBookingWindow : Window
    {
        HotelDbContext _db;
        public AddBookingWindow(HotelDbContext db)
        {
            InitializeComponent();

            _db = db;
        }


        public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
        {
            // Проверяем корректность дат
            if (checkOut <= checkIn)
                return false; // Нельзя — заезд позже или равен выезду

            // Проверяем наличие пересекающихся подтверждённых броней
            bool hasConflict = _db.Bookings
                .Any(b =>
                    b.RoomId == roomId &&
                                       
                    ((checkIn > b.CheckInDate && checkIn < b.CheckOutDate) ||
                    (checkOut > b.CheckInDate && checkOut < b.CheckOutDate))
                );

            MessageBox.Show($"{roomId} {checkIn} {checkOut} {hasConflict}");
            // Если конфликты есть — номер занят
            return hasConflict;
        }


        private string GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {


            var rooms_free = _db.Rooms
                .Include(r => r.Bookings)
                .Where(room =>
                        room.Bookings.All(b =>
                                /// пересечение интервалов
                            ((checkIn < b.CheckInDate || checkIn > b.CheckOutDate) &&
                            (checkOut < b.CheckInDate || checkOut > b.CheckOutDate))
                    )
                )
                .ToList();

           

            string s = "";
            foreach (var r in rooms_free)
            {
                s +=
                    $"Номер: {r.RoomId}\n" +
                    $"Тип: {r.RoomType}\n" +
                    $"Цена за ночь: {r.PricePerNight} руб.\n" +
                    $"Описание: {r.Description}\n" +
                    $"---------------------------------------\n";
            }
            return s;
    
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Free_Click(object sender, RoutedEventArgs e)
        {
            DateTime checkIn = CheckInPicker.SelectedDate.Value;
            DateTime checkOut = CheckOutPicker.SelectedDate.Value;
            MessageBox.Show(GetAvailableRooms(checkIn, checkOut));
        }



        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            var room = _db.Rooms.First(r => r.RoomId == (int)RoomBox.SelectedValue);
            int nights = (CheckOutPicker.SelectedDate.Value - CheckInPicker.SelectedDate.Value).Days;
            decimal totalCost = nights * room.PricePerNight;

            txtTotalCost.Text = totalCost.ToString();
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            int roomId = (int)RoomBox.SelectedValue;
            DateTime checkIn = CheckInPicker.SelectedDate.Value;
            DateTime checkOut = CheckOutPicker.SelectedDate.Value;

            bool not_available = IsRoomAvailable(roomId, checkIn, checkOut);

            if (not_available)
                MessageBox.Show("Номер занят в выбранные даты!", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
            else
                MessageBox.Show("Номер свободен!", "Проверка", MessageBoxButton.OK, MessageBoxImage.Information);
            
        }

        
    }
}
