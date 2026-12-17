using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using WpfApp.Helper;
using WpfApp.Model;
using WpfApp.View;

namespace WpfApp.ViewModel
{
    public class RoleViewModel
    {
        public ObservableCollection<Role> ListRole { get; } = new ObservableCollection<Role>();
        public Role SelectedRole { get; set; }
        public RelayCommand AddRole { get; }
        public RelayCommand EditRole { get; }
        public RelayCommand DeleteRole { get; }

        public RoleViewModel()
        {
            AddRole = new RelayCommand(_ => Run(Add));
            EditRole = new RelayCommand(_ => Run(Edit), _ => SelectedRole != null);
            DeleteRole = new RelayCommand(_ => Run(Delete), _ => SelectedRole != null);
            Run(GetRoles);
        }

        private void GetRoles()
        {
            using (var context = new CompanyEntities())
            {
                var items = context.Roles.AsNoTracking().OrderBy(item => item.Id).ToList();
                ListRole.Clear();
                foreach (var item in items)
                    ListRole.Add(item);
            }
        }

        private void Add()
        {
            var edited = new Role {  };
            var window = new WindowNewRole { Title = "Добавить должность", DataContext = edited };
            if (window.ShowDialog() != true)
                return;
            using (var context = new CompanyEntities())
            {
                context.Roles.Add(edited);
                context.SaveChanges();
            }
            GetRoles();
        }

        private void Edit()
        {
            var edited = new Role { Id = SelectedRole.Id, NameRole = SelectedRole.NameRole };
            var window = new WindowNewRole { Title = "Редактировать должность", DataContext = edited };
            if (window.ShowDialog() != true)
                return;
            using (var context = new CompanyEntities())
            {
                var entity = context.Roles.Find(edited.Id);
                if (entity != null)
                {
                    entity.NameRole = edited.NameRole;
                    context.SaveChanges();
                }
            }
            GetRoles();
        }

        private void Delete()
        {
            int id = SelectedRole.Id;
            if (MessageBox.Show("Удалить запись №" + id + "?", "Подтверждение",
                MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
                return;
            using (var context = new CompanyEntities())
            {
                var entity = context.Roles.Find(id);
                if (entity != null)
                {
                    if (context.Persons.Any(person => person.RoleId == entity.Id))
                    {
                        MessageBox.Show("Эта должность назначена сотрудникам.");
                        return;
                    }
                    context.Roles.Remove(entity);
                    context.SaveChanges();
                }
            }
            GetRoles();
        }

        private static void Run(Action operation)
        {
            try
            {
                operation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Ошибка работы с базой данных",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}