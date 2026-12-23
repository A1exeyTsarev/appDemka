using appDemka.AppData;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace appDemka.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        public static int CurrentUserId;
        public static string CurrentRoleName;
        public static string CurrentUserName;
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TbLogin.Text))
                {
                    MessageBox.Show("Введите логин", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var user = AppConnect.model01.Users.FirstOrDefault(x => x.Login==TbLogin.Text);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                CurrentUserId=user.Id;
                CurrentRoleName=user.Roles.RoleName;
                CurrentUserName= $"{user.Surname} {user.FirstName} {user.Patronymic}";
                MessageBox.Show($"Добро пожаловать, {user.FirstName}!" + $"Роль, {user.Roles.RoleName}", "Успех", 
                    MessageBoxButton.OK, MessageBoxImage.Information);

                AppFrame.MainFrame.Navigate(new ObuvPage());

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void GestButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUserId = 0;
            CurrentRoleName = "Гость";   // ← Такой роли нет в БД, поэтому прав не будет
            CurrentUserName = "Гость";
            MessageBox.Show("Вы вошли как гость", "Успех", 
                MessageBoxButton.OK, MessageBoxImage.Information);

            AppFrame.MainFrame.Navigate(new ObuvPage());
        }
    }
}
