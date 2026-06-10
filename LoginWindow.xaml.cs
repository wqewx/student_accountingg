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

namespace yp
{
    public partial class LoginWindow : Window
    {
        //поля логина и пароля
        private const string CorrectLogin = "dean";
        private const string CorrectPassword = "univer123";
        public LoginWindow()
        {
            InitializeComponent();
        }

        //метод входа в систему
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            //если логин и пароль верные открываем главное и закрываем окно авторизации
            if (LoginBox.Text==CorrectLogin & PasswordBox.Password == CorrectPassword)
            {
                new MainWindow().Show();
                this.Close();
            }
            //иначе выводим сообщение об ошибке и очищаем поля
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                LoginBox.Clear();
                PasswordBox.Clear();
            }
        }

        //метод выхода из системы
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            //сообщение подтверждения выхода
            MessageBoxResult result = MessageBox.Show("Вы действительно хотие выйти?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            //если подтверждаем, то выход из программы
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}
