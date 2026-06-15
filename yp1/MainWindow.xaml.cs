using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using yp1.Data;
using yp1.Models;

namespace yp1
{
    public partial class MainWindow : Window
    {
        private AppDbContext db;
        private Polzovateli selectedUser;
        private Bronirovaniya selectedBooking;
        private Platezhi selectedPayment;
        private string currentUserRole;

        public MainWindow(string userRole = "Operator")
        {
            InitializeComponent();
            currentUserRole = userRole;
            InitializeDatabase();
            LoadData();
            LoadComboboxes();
            ApplyRoleRestrictions();
        }

        private void ApplyRoleRestrictions()
        {
            if (currentUserRole == "Operator")
            {
                btnSaveUser.Visibility = Visibility.Collapsed;
                btnClearUser.Visibility = Visibility.Collapsed;
                btnDeleteUser.Visibility = Visibility.Collapsed;

                btnSaveBooking.Visibility = Visibility.Collapsed;
                btnClearBooking.Visibility = Visibility.Collapsed;
                btnDeleteBooking.Visibility = Visibility.Collapsed;

                btnSavePayment.Visibility = Visibility.Collapsed;
                btnClearPayment.Visibility = Visibility.Collapsed;
                btnDeletePayment.Visibility = Visibility.Collapsed;
                

                btnDeleteUser.IsEnabled = false;
                btnDeleteBooking.IsEnabled = false;
                btnDeletePayment.IsEnabled = false;

                UsersGrid.IsReadOnly = true;
                BookingsGrid.IsReadOnly = true;
                PaymentsGrid.IsReadOnly = true;

                UsersGrid.CanUserAddRows = false;
                BookingsGrid.CanUserAddRows = false;
                PaymentsGrid.CanUserAddRows = false;

                dpStartDate.IsEnabled = false;
                dpEndDate.IsEnabled = false;
                
            }
            else // Admin
            {
                btnSaveUser.Visibility = Visibility.Visible;
                btnClearUser.Visibility = Visibility.Visible;
                btnSaveBooking.Visibility = Visibility.Visible;
                btnClearBooking.Visibility = Visibility.Visible;
                btnSavePayment.Visibility = Visibility.Visible;
                btnClearPayment.Visibility = Visibility.Visible;

                UsersGrid.IsReadOnly = false;
                BookingsGrid.IsReadOnly = false;
                PaymentsGrid.IsReadOnly = false;

                dpStartDate.IsEnabled = true;
                dpEndDate.IsEnabled = true;
            }

        }

        private void InitializeDatabase()
        {
            db = new AppDbContext();
            db.Database.EnsureCreated();
        }

        private void LoadData()
        {
            LoadUsers();
            LoadBookings();
            LoadPayments();
            UpdateStatistics();
        }

        private void LoadUsers()
        {
            db.ChangeTracker.Clear();
            db.Polzovatelis.Load();
            UsersGrid.ItemsSource = db.Polzovatelis.Local.ToObservableCollection();
        }

        private void LoadBookings()
        {
            db.ChangeTracker.Clear();
            var bookings = db.Bronirovaniyas.Include(b => b.Polzovateli).ToList();
            BookingsGrid.ItemsSource = bookings;


        }

        private void LoadPayments()
        {
            db.ChangeTracker.Clear();
            var payments = db.Platezhis.ToList();
            PaymentsGrid.ItemsSource = payments;
        }

        private void LoadComboboxes()
        {
            cmbUser.ItemsSource = db.Polzovatelis.ToList();
            cmbBooking.ItemsSource = db.Bronirovaniyas.ToList();
        }

        private void UpdateStatistics()
        {
            txtTotalUsers.Text = db.Polzovatelis.Count().ToString();
            txtTotalBookings.Text = db.Bronirovaniyas.Count().ToString();
            txtTotalPayments.Text = db.Platezhis.Count().ToString();

            var totalRevenue = db.Platezhis.Sum(p => p.stoimost);
            txtTotalRevenue.Text = $"{totalRevenue:C}";

            txtCashTotal.Text = $"Наличные: {db.Platezhis.Where(p => p.sposob_oplati == "Наличные").Sum(p => p.stoimost):C}";
            txtCardTotal.Text = $"Карта: {db.Platezhis.Where(p => p.sposob_oplati == "Карта").Sum(p => p.stoimost):C}";
            txtOnlineTotal.Text = $"Онлайн перевод: {db.Platezhis.Where(p => p.sposob_oplati == "Онлайн перевод").Sum(p => p.stoimost):C}";

            if (db.Platezhis.Count() > 0)
                txtAveragePayment.Text = $"Средний платёж: {totalRevenue / db.Platezhis.Count():C}";
        }

        private void RefreshAll()
        {
            LoadData();
            LoadComboboxes();
        }

        private void SaveUser_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFIO.Text))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedUser == null)
            {
                var newUser = new Polzovateli
                {
                    FIO = txtFIO.Text,
                    pochta = txtPochta.Text,
                    telefon = txtTelefon.Text
                };
                db.Polzovatelis.Add(newUser);
            }
            else
            {
                selectedUser.FIO = txtFIO.Text;
                selectedUser.pochta = txtPochta.Text;
                selectedUser.telefon = txtTelefon.Text;
            }

            db.SaveChanges();
            RefreshAll();
            ClearUserForm();
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя '{selectedUser.FIO}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                db.ChangeTracker.Clear();
                var userToDelete = db.Polzovatelis.Find(selectedUser.PolzovateliId);
                if (userToDelete != null)
                {
                    db.Polzovatelis.Remove(userToDelete);
                    db.SaveChanges();
                    RefreshAll();
                    ClearUserForm();
                }
            }
        }

        private void ClearUserForm_Click(object sender, RoutedEventArgs e)
        {
            ClearUserForm();
        }

        private void ClearUserForm()
        {
            txtFIO.Text = "";
            txtPochta.Text = "";
            txtTelefon.Text = "";
            selectedUser = null;
        }

        private void UsersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedUser = UsersGrid.SelectedItem as Polzovateli;
            if (selectedUser != null)
            {
                txtFIO.Text = selectedUser.FIO;
                txtPochta.Text = selectedUser.pochta;
                txtTelefon.Text = selectedUser.telefon;
            }
        }

        private void SearchUser_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchTerm = txtSearchUser.Text.ToLower();
            var users = db.Polzovatelis.ToList();

            if (string.IsNullOrWhiteSpace(searchTerm) || searchTerm == "поиск по фио, почте или телефону...")
                UsersGrid.ItemsSource = users;
            else
                UsersGrid.ItemsSource = users.Where(u => u.FIO.ToLower().Contains(searchTerm) ||
                                                          u.pochta.ToLower().Contains(searchTerm) ||
                                                          u.telefon.Contains(searchTerm)).ToList();
        }

        private void SaveBooking_Click(object sender, RoutedEventArgs e)
        {
            if (cmbUser.SelectedValue == null)
            {
                MessageBox.Show("Выберите пользователя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int stoimost = 0;
            if (!string.IsNullOrWhiteSpace(txtBookingStoimost.Text))
                int.TryParse(txtBookingStoimost.Text, out stoimost);

            if (selectedBooking == null)
            {
                var newBooking = new Bronirovaniya
                {
                    data_broni = dpBookingDate.SelectedDate ?? DateTime.Now,
                    stoimost = stoimost,
                    PolzovateliId = (int)cmbUser.SelectedValue
                };
                db.Bronirovaniyas.Add(newBooking);
            }
            else
            {
                selectedBooking.data_broni = dpBookingDate.SelectedDate ?? DateTime.Now;
                selectedBooking.stoimost = stoimost;
                selectedBooking.PolzovateliId = (int)cmbUser.SelectedValue;
            }

            db.SaveChanges();
            RefreshAll();
            ClearBookingForm();
        }

        private void DeleteBooking_Click(object sender, RoutedEventArgs e)
        {
            if (selectedBooking == null)
            {
                MessageBox.Show("Выберите бронирование для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить бронирование #{selectedBooking.BronirovaniyaId}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                db.ChangeTracker.Clear();
                var bookingToDelete = db.Bronirovaniyas.Find(selectedBooking.BronirovaniyaId);
                if (bookingToDelete != null)
                {
                    db.Bronirovaniyas.Remove(bookingToDelete);
                    db.SaveChanges();
                    RefreshAll();
                    ClearBookingForm();
                }
            }
        }

        private void ClearBookingForm_Click(object sender, RoutedEventArgs e)
        {
            ClearBookingForm();
        }

        private void ClearBookingForm()
        {
            cmbUser.SelectedIndex = -1;
            dpBookingDate.SelectedDate = DateTime.Now;
            txtBookingStoimost.Text = "";
            selectedBooking = null;
        }

        private void BookingsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedBooking = BookingsGrid.SelectedItem as Bronirovaniya;
            if (selectedBooking != null)
            {
                cmbUser.SelectedValue = selectedBooking.PolzovateliId;
                dpBookingDate.SelectedDate = selectedBooking.data_broni;
                txtBookingStoimost.Text = selectedBooking.stoimost.ToString();
            }
        }

        private void DateFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyDateFilter();
        }

        private void ClearDateFilter_Click(object sender, RoutedEventArgs e)
        {
            dpStartDate.SelectedDate = null;
            dpEndDate.SelectedDate = null;
            LoadBookings();
        }

        private void ApplyDateFilter()
        {
            var startDate = dpStartDate.SelectedDate;
            var endDate = dpEndDate.SelectedDate;
            var bookings = db.Bronirovaniyas.Include(b => b.Polzovateli).ToList();

            if (startDate.HasValue)
                bookings = bookings.Where(b => b.data_broni.Date >= startDate.Value.Date).ToList();
            if (endDate.HasValue)
                bookings = bookings.Where(b => b.data_broni.Date <= endDate.Value.Date).ToList();

            BookingsGrid.ItemsSource = bookings;
        }

        private void SavePayment_Click(object sender, RoutedEventArgs e)
        {
            if (cmbBooking.SelectedValue == null)
            {
                MessageBox.Show("Выберите бронирование!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int stoimost = 0;
            if (!string.IsNullOrWhiteSpace(txtPaymentStoimost.Text))
                int.TryParse(txtPaymentStoimost.Text, out stoimost);

            if (selectedPayment == null)
            {
                var newPayment = new Platezhi
                {
                    stoimost = stoimost,
                    data_platezha = DateTime.Now,
                    sposob_oplati = (cmbPaymentMethod.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Наличные",
                    BronirovaniyaId = (int)cmbBooking.SelectedValue
                };
                db.Platezhis.Add(newPayment);
            }
            else
            {
                selectedPayment.stoimost = stoimost;
                selectedPayment.sposob_oplati = (cmbPaymentMethod.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Наличные";
                selectedPayment.BronirovaniyaId = (int)cmbBooking.SelectedValue;
            }

            db.SaveChanges();
            RefreshAll();
            ClearPaymentForm();
        }

        private void DeletePayment_Click(object sender, RoutedEventArgs e)
        {
            if (selectedPayment == null)
            {
                MessageBox.Show("Выберите платеж для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить платеж #{selectedPayment.PlatezhiId} на сумму {selectedPayment.stoimost}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                db.ChangeTracker.Clear();
                var paymentToDelete = db.Platezhis.Find(selectedPayment.PlatezhiId);
                if (paymentToDelete != null)
                {
                    db.Platezhis.Remove(paymentToDelete);
                    db.SaveChanges();
                    RefreshAll();
                    ClearPaymentForm();
                }
            }
        }

        private void ClearPaymentForm_Click(object sender, RoutedEventArgs e)
        {
            ClearPaymentForm();
        }

        private void ClearPaymentForm()
        {
            cmbBooking.SelectedIndex = -1;
            txtPaymentStoimost.Text = "";
            cmbPaymentMethod.SelectedIndex = 0;
            selectedPayment = null;
        }

        private void PaymentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedPayment = PaymentsGrid.SelectedItem as Platezhi;
            if (selectedPayment != null)
            {
                cmbBooking.SelectedValue = selectedPayment.BronirovaniyaId;
                txtPaymentStoimost.Text = selectedPayment.stoimost.ToString();
                cmbPaymentMethod.SelectedItem = selectedPayment.sposob_oplati;
            }
        }

        

        private void RefreshStatistics_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatistics();
            MessageBox.Show("Статистика обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}