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

namespace WpfApp1.Страницы
{
    /// <summary>
    /// Логика взаимодействия для УслугиPage.xaml
    /// </summary>
    public partial class УслугиPage : Page
    {
        public УслугиPage()
        {
            InitializeComponent();
            DGridClients.ItemsSource = TimurEntities.GetContext().Услуги.ToList();
        }

        private void Zakaz_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
