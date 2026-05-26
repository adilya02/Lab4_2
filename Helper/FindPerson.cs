using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Lab_4._1.Model;
using Lab_4._1.ViewModel;
using System.Windows;

namespace Lab_4._1.Helper
{
    public class FindPerson
    {
        private int id;
        public FindPerson(int id)
        {
            this.id = id;
        }
        public bool PersonPredicate(Person person)
        {
            return person.Id == id;
        }
    }
}

