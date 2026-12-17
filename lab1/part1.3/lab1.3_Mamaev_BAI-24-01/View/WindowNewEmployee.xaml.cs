using System.Windows;
using WpfApp.Model;
using WpfApp.ViewModel;

namespace WpfApp.View
{
    /// <summary>
    /// Логика взаимодействия для WindowNewEmployee.xaml
    /// </summary>
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee()
        {
            InitializeComponent();
            // список должностей для выбора в ComboBox
            RoleViewModel vmRole = new RoleViewModel();
            CbRole.ItemsSource = vmRole.ListRole;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // выделение в списке должности редактируемого сотрудника
            PersonDpo person = DataContext as PersonDpo;
            if (person != null)
            {
                foreach (Role r in CbRole.Items)
                {
                    if (r.NameRole == person.RoleName)
                    {
                        CbRole.SelectedItem = r;
                        break;
                    }
                }
            }
            // у нового сотрудника должность еще не задана
            if (CbRole.SelectedItem == null)
            {
                CbRole.SelectedIndex = 0;
            }
        }

        private void BtSave_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
