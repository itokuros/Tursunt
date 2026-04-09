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

namespace Tursunt
{
    /// <summary>
    /// Логика взаимодействия для startpage.xaml
    /// </summary>
    public partial class startpage : Page
    {
        public startpage()
        {
            InitializeComponent();
        }
        private void BtnGo_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new HiPage());
        }
    }
}
