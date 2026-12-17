using System.Collections.ObjectModel;
using WpfApp.Model;

namespace WpfApp.ViewModel
{
    public class RoleViewModel
    {
        public ObservableCollection<Role> ListRole { get; set; } = new ObservableCollection<Role>();

        public RoleViewModel()
        {
            this.ListRole.Add(new Role
            {
                Id = 1,
                NameRole = "Начальник"
            });
            this.ListRole.Add(new Role
            {
                Id = 2,
                NameRole = "Технолог"
            });
            this.ListRole.Add(new Role
            {
                Id = 3,
                NameRole = "Разработчик"
            });
        }
    }
}
