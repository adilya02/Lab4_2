using Lab_4._1.Annotations;
using Lab_4._1.Helper;
using Lab_4._1.Model;
using Lab_4._1.View;
using Newtonsoft.Json;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Lab_4._1.ViewModel
{
    public class PersonViewModel : INotifyPropertyChanged
    {
        readonly string path = @"D:\Учеба\6 семестр\ВП\Lab_4.2_JSON\DataModels\PersonData.json";

        private PersonDPO _selectedPersonDPO;
        public PersonDPO SelectedPersonDPO
        {
            get => _selectedPersonDPO;
            set
            {
                _selectedPersonDPO = value;
                OnPropertyChanged("SelectedPersonDPO");
                EditPerson.CanExecute(true);  
                DeletePerson.CanExecute(true);
            }
        }

        public ObservableCollection<Person> ListPerson { get; set; }
        public ObservableCollection<PersonDPO> ListPersonDPO { get; set; }

        string _jsonPersons = string.Empty;
        public string Error { get; set; }
        public string Message { get; set; }

        public PersonViewModel()
        {
            ListPerson = new ObservableCollection<Person>();
            ListPersonDPO = new ObservableCollection<PersonDPO>();
            ListPerson = LoadPerson();
            ListPersonDPO = GetListPersonDPO();
        }

        #region AddPerson

        private RelayCommand _addPerson;
        public RelayCommand AddPerson
        {
            get
            {
                return _addPerson ?? (_addPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee
                    {
                        Title = "Новый сотрудник",
                    };

                    int maxIdPerson = MaxId() + 1;
                    PersonDPO per = new PersonDPO
                    {
                        Id = maxIdPerson,
                        Birthday = DateTime.Now.ToString("dd.MM.yyyy")
                    };

                    wnPerson.DataContext = per;

                    if (wnPerson.ShowDialog() == true)
                    {
                        var r = (Role)wnPerson.CbRole.SelectedItem;
                        if (r != null)
                        {
                            per.RoleName = r.NameRole;
                            ListPersonDPO.Add(per);

                            Person p = new Person();
                            p = p.CopyFromPersonDPO(per);
                            ListPerson.Add(p);
                            try
                            {
                                SaveChanges(ListPerson);
                                GetListPersonDPO();
                                SelectedPersonDPO = per;
                            }
                            catch (Exception e)
                            {
                                Error = "Ошибка добавления данных в json файл\n" + e.Message;
                            }
                        }
                    }
                }, (obj) => true));
            }
        }

        #endregion

        #region EditPerson

        private RelayCommand _editPerson;
        public RelayCommand EditPerson
        {
            get
            {
                return _editPerson ?? (_editPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee()
                    {
                        Title = "Редактирование данных сотрудника"
                    };

                    PersonDPO personDPO = SelectedPersonDPO;
                    var tempPerson = personDPO.ShallowCopy();
                    wnPerson.DataContext = tempPerson;

                    if (wnPerson.ShowDialog() == true)
                    {
                        var r = (Role)wnPerson.CbRole.SelectedItem;
                        if (r!=null)
                        {
                            personDPO.RoleName = r.NameRole;
                            personDPO.FirstName = tempPerson.FirstName;
                            personDPO.LastName = tempPerson.LastName;
                            personDPO.Birthday = tempPerson.Birthday;

                            var per = ListPerson.FirstOrDefault(p => p.Id == personDPO.Id);
                            if (per != null)
                            {
                                per.FirstName = personDPO.FirstName;
                                per.LastName = personDPO.LastName;
                                per.Birthday = personDPO.Birthday;
                                per.RoleId = r.Id;
                            }
                            try
                            {
                                SaveChanges(ListPerson);
                                GetListPersonDPO();
                            }
                            catch (Exception e)
                            {
                                Error = "Ошибка редактированияданных в json файл\n" + e.Message;
                            }
                        }
                        else
                        {
                            Message = "Нобходимо выбрать должность сотрудника.";
                        }
                    }
                }, (obj) => SelectedPersonDPO != null && ListPersonDPO.Count > 0));
            }
        }

        #endregion

        #region DeletePerson

        private RelayCommand _deletePerson;
        public RelayCommand DeletePerson
        {
            get
            {
                return _deletePerson ??
                (_deletePerson = new RelayCommand(obj =>
                {
                    PersonDPO    person = SelectedPersonDPO;
                    MessageBoxResult result = MessageBox.Show("Удалить данные по сотруднику: \n" +
                        person.LastName + " " + person.FirstName,
                        "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.OK)
                    {
                        try
                        {
                            ListPersonDPO.Remove(person);

                            var per = ListPerson.FirstOrDefault(p => p.Id == person.Id);
                            if (per != null)
                            {
                                ListPerson.Remove(per);

                                SaveChanges(ListPerson);
                                GetListPersonDPO();
                                
                            }
                        }
                        catch (Exception e)
                        {
                            Error = "Ошибка удаления данных\n" + e.Message;
                        }
                    }
                }, (obj) => SelectedPersonDPO != null && ListPersonDPO.Count > 0));
            }
        }

        #endregion

        #region Method

        public ObservableCollection<Person> LoadPerson()
        {
            _jsonPersons = File.ReadAllText(path);
            if (_jsonPersons != null)
            {
                ListPerson = JsonConvert.DeserializeObject<ObservableCollection<Person>>(_jsonPersons);
                return ListPerson;
            }
            else
            {
                return null;
            }
        }
        public ObservableCollection<PersonDPO> GetListPersonDPO()
        {
            ListPersonDPO.Clear();
            foreach (var person in ListPerson)
            {
                PersonDPO p = new PersonDPO();
                p = p.CopyFromPerson(person);
                ListPersonDPO.Add(p);
            }
            return ListPersonDPO;
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var r in this.ListPerson)
            {
                if (max < r.Id)
                {
                    max = r.Id;
                }
                ;
            }
            return max;
        }

        private void SaveChanges(ObservableCollection<Person> listPersons)
        {
            var jsonPerson = JsonConvert.SerializeObject(listPersons);
            try
            {
                using (StreamWriter writer = File.CreateText(path))
                {
                    writer.Write(jsonPerson);
                }
            }
            catch (IOException e)
            {
                Error = "Ошибка записи json файла /n" + e.Message;
            }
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
                Birthday = person.Birthday  // ← строка уже в формате "dd.MM.yyyy"
            };
        }

        

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;
        [INotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}