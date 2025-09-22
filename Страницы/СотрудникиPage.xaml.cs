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
    /// Логика взаимодействия для СотрудникиPage.xaml
    /// </summary>
    public partial class СотрудникиPage : Page
    {
        public СотрудникиPage()
        {
            InitializeComponent();
            DGridClients.ItemsSource = TimurEntities.GetContext().Сотрудники.ToList();
        }

        private void Zakaz_Click(object sender, RoutedEventArgs e)
        {
            var hotelsForRemoving = DGridClients.SelectedItems.Cast<Сотрудники>().ToList();
            if (MessageBox.Show($"Вы точно хотите удалить следующие {hotelsForRemoving.Count()} элементов?", "Внимание!",
            MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    TimurEntities.GetContext().Сотрудники.RemoveRange(hotelsForRemoving);
                    TimurEntities.GetContext().SaveChanges();
                    MessageBox.Show("Запись удалена!");

                    DGridClients.ItemsSource = TimurEntities.GetContext().Сотрудники.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }
    }
}
