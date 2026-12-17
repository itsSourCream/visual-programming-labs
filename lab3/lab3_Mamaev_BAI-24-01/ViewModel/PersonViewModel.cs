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
    public class PersonViewModel
    {
        public ObservableCollection<Person> ListPerson { get; } = new ObservableCollection<Person>();
        public Person SelectedPerson { get; set; }
        public RelayCommand AddPerson { get; }
        public RelayCommand EditPerson { get; }
        public RelayCommand DeletePerson { get; }

        public PersonViewModel()
        {
            AddPerson = new RelayCommand(_ => Run(Add));
            EditPerson = new RelayCommand(_ => Run(Edit), _ => SelectedPerson != null);
            DeletePerson = new RelayCommand(_ => Run(Delete), _ => SelectedPerson != null);
            Run(GetPersons);
        }

        private void GetPersons()
        {
            using (var context = new CompanyEntities())
            {
                var items = context.Persons.Include(person => person.Role).AsNoTracking().OrderBy(item => item.Id).ToList();
                ListPerson.Clear();
                foreach (var item in items)
                    ListPerson.Add(item);
            }
        }

        private void Add()
        {
            var edited = new Person { Birthday = DateTime.Today };
            var window = new WindowNewEmployee { Title = "Добавить сотрудника", DataContext = edited };
            if (window.ShowDialog() != true)
                return;
            using (var context = new CompanyEntities())
            {
                context.Persons.Add(edited);
                context.SaveChanges();
            }
            GetPersons();
        }

        private void Edit()
        {
            var edited = new Person { Id = SelectedPerson.Id, LastName = SelectedPerson.LastName, FirstName = SelectedPerson.FirstName, Birthday = SelectedPerson.Birthday, RoleId = SelectedPerson.RoleId };
            var window = new WindowNewEmployee { Title = "Редактировать сотрудника", DataContext = edited };
            if (window.ShowDialog() != true)
                return;
            using (var context = new CompanyEntities())
            {
                var entity = context.Persons.Find(edited.Id);
                if (entity != null)
                {
                    entity.LastName = edited.LastName;
                    entity.FirstName = edited.FirstName;
                    entity.Birthday = edited.Birthday;
                    entity.RoleId = edited.RoleId;
                    context.SaveChanges();
                }
            }
            GetPersons();
        }

        private void Delete()
        {
            int id = SelectedPerson.Id;
            if (MessageBox.Show("Удалить запись №" + id + "?", "Подтверждение",
                MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
                return;
            using (var context = new CompanyEntities())
            {
                var entity = context.Persons.Find(id);
                if (entity != null)
                {
                    context.Persons.Remove(entity);
                    context.SaveChanges();
                }
            }
            GetPersons();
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