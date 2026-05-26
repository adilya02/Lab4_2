using Lab_4._1.ViewModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace Lab_4._1.Model
{
    public class PersonDPO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _roleName;
        public string RoleName
        {
            get => _roleName;
            set
            {
                _roleName = value;
                OnPropertyChanged(nameof(RoleName));
            }
        }

        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged(nameof(FirstName));
            }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged(nameof(LastName));
            }
        }

        private string _birthday;
        public string Birthday
        {
            get => _birthday;
            set
            {
                _birthday = value;
                OnPropertyChanged(nameof(Birthday));
            }
        }

        public PersonDPO() { }

        public PersonDPO(int id, string roleName, string firstName, string lastName, string birthday)
        {
            Id = id;
            RoleName = roleName;
            FirstName = firstName;
            LastName = lastName;
            Birthday = birthday;
        }

        public PersonDPO ShallowCopy()
        {
            return (PersonDPO)this.MemberwiseClone();
        }

        public PersonDPO CopyFromPerson(Person person)
        {
            var roleViewModel = new RoleViewModel();
            string role = string.Empty;

            foreach (var r in roleViewModel.ListRole)
            {
                if (r.Id == person.RoleId)
                {
                    role = r.NameRole;
                    break;
                }
            }

            return new PersonDPO
            {
                Id = person.Id,
                RoleName = role,
                FirstName = person.FirstName,
                LastName = person.LastName,
                Birthday = person.Birthday
            };
        }

        public static string GetStringBirthday(string birthday)
        {
            if (DateTime.TryParse(birthday, out DateTime date))
            {
                return date.ToString("dd.MM.yyyy");
            }
            return birthday;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}