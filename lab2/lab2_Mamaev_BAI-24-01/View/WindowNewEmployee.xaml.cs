using System;
using System.Windows;
using System.Windows.Input;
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

        // Явное переключение фокуса не дает скрытому TextBox немедленно появиться снова.
        private void tbBirthday_PreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            e.Handled = true;
            tbBirthday.Visibility = Visibility.Hidden;
            ClBirthday.Focus();
        }

        private void tbBirthday_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (ClBirthday == null) return;
            ClBirthday.Visibility = tbBirthday.Visibility == Visibility.Hidden
                ? Visibility.Visible : Visibility.Hidden;
        }

        private void ClBirthday_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!ClBirthday.IsKeyboardFocusWithin && !ClBirthday.IsDropDownOpen)
                    tbBirthday.ClearValue(VisibilityProperty);
            }));
        }

        private void BtSave_Click(object sender, RoutedEventArgs e)
        {
            if (ClBirthday.IsVisible)
            {
                ClBirthday.GetBindingExpression(System.Windows.Controls.DatePicker.SelectedDateProperty).UpdateSource();
            }
            PersonDpo person = DataContext as PersonDpo;
            if (person == null || String.IsNullOrWhiteSpace(person.Birthday))
            {
                MessageBox.Show("Выберите корректную дату рождения.");
                return;
            }
            try
            {
                if (person != null) person.Birthday = PersonDpo.GetStringBirthday(person.Birthday);
            }
            catch (FormatException)
            {
                MessageBox.Show("Выберите корректную дату рождения.");
                return;
            }
            DialogResult = true;
        }
    }
}
