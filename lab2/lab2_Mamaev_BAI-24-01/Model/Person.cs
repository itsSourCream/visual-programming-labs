using System;
using WpfApp.ViewModel;

namespace WpfApp.Model
{
    public class Person
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Birthday { get; set; }

        public Person() { }

        public Person(int id, int roleId, string firstName, string lastName, string birthday)
        {
            this.Id = id;
            this.RoleId = roleId;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Birthday = birthday;
        }

        /// <summary>
        /// копирование данных из класса PersonDpo
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public Person CopyFromPersonDpo(PersonDpo p)
        {
            RoleViewModel vmRole = new RoleViewModel();
            int roleId = 0;
            foreach (var r in vmRole.ListRole)
            {
                if (r.NameRole == p.RoleName)
                {
                    roleId = r.Id;
                    break;
                }
            }
            this.Id = p.Id;
            this.RoleId = roleId;
            this.FirstName = p.FirstName;
            this.LastName = p.LastName;
            this.Birthday = p.Birthday;
            return this;
        }
    }
}
