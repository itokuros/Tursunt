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
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private fields _currentfields = new fields();

        public AddEditPage(fields selectedfields)
        {
            InitializeComponent();
            if (selectedfields != null)
                _currentfields = selectedfields;
            DataContext = _currentfields;
            
        }


        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(_currentfields.field_name))
                errors.AppendLine("Укажите название месторождения");
            if (_currentfields.discovery_year < 1961 || _currentfields.discovery_year > 2026)
                errors.AppendLine("Укажите год обнаружения с 1961 по 2026");
            if (string.IsNullOrWhiteSpace(_currentfields.location))
                errors.AppendLine("Укажите локацию");
            
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            if (_currentfields.field_id == 0)
                TursuntEntities.GetContext().fields.Add(_currentfields);
            try
            {
                TursuntEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
