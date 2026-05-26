using Lab_4._1.ViewModel;
using System;
using System.Linq;


namespace Lab_4._1.Model
{
    public class Person
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Birthday { get; set; }

        public Person CopyFromPersonDPO(PersonDPO personDPO)
        {
            return new Person
            {
                Id = personDPO.Id,
                RoleId = GetRoleIdByName(personDPO.RoleName),
                FirstName = personDPO.FirstName,
                LastName = personDPO.LastName,
                Birthday = personDPO.Birthday
            };
        }

        private int GetRoleIdByName(string roleName)
        {
            var roleViewModel = new RoleViewModel();
            var role = roleViewModel.ListRole.FirstOrDefault(r => r.NameRole == roleName);
            return role?.Id ?? 0;
        }
    }
}