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
using appDemka.AppData;

namespace appDemka.Pages
{
    

    public partial class ObuvPage : Page
    {
        public ObuvPage()
        {
            InitializeComponent();
            Load();
            TbName.Text = LoginPage.CurrentUserName;
            TbRole.Text = LoginPage.CurrentRoleName;
            checkRole();
        }
        void Load()
        {
            var list = AppConnect.model01.Products.ToList();
            ListProduct.ItemsSource = list;
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.MainFrame.Navigate(new LoginPage());
        }       
        
        private void checkRole()
        {
            if(LoginPage.CurrentRoleName== "Администратор" || LoginPage.CurrentRoleName == "Менеджер")
                {
                    ButtonAdd.Visibility = Visibility.Visible;
                    ButtonDelete.Visibility = Visibility.Visible;
                    ButtonEdit.Visibility = Visibility.Visible;
                }
        }
        
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            
        }
        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {

        }
        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {

        }
        
        private void ButtonOrders_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
