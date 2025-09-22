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
using WpfApp1._0000;
using WpfApp1.Страницы;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public static event Action<string> SearchRequested;
        public MainWindow()
        {
            InitializeComponent();

            AppFrame.MainFrame = MainFrame;
        }

        private void Clients_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new КлиентыPage());
        }

        private void Yslygi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Данный раздел находится в доработке, просим прощения");
        }

        private void Servis_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new СервисPage());
        }

        private void Otziv_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ОтзывыPage());
        }

        private void Zakaz_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ЗаказыPage());
        }

        private void Sotryd_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new СотрудникиPage());
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mnw = new MainWindow();
            mnw.Show();
            this.Close();
        }
    }
}
