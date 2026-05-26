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
    public class FindRole
    {
        private int id;
        public FindRole(int id)
        {
            this.id = id;
        }
        public bool RolePredicate(Role role)
        {
            return role.Id == id;
        }
    }
}

