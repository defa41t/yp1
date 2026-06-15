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
using System.Windows.Shapes;
using yp1.Data;
using yp1.Models;

namespace yp1
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private AppDbContext db = new AppDbContext();

        public LoginWindow()
        {
            InitializeComponent();

            if (!db.Users.Any())
            {
                db.Users.Add(new User
                {
                    Login = "admin",
                    Password = "admin",
                    Role = "Admin"
                });
            
                db.Users.Add(new User
                {
                    Login = "operator",
                    Password = "operator",
                    Role = "Operator"
                });

                db.SaveChanges();
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                string role = user.Role ?? "Operator";

                MainWindow mainWindow = new MainWindow(role);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
