using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace pr_7_ungman
{
    public class Doctor
    {
        private int _id = 1;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        private string _name = "Имя";
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }


        private string _lastName = "Фамилия";
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }
        private string _middleName = "Отчество";
        public string MiddleName
        {
            get => _middleName;
            set { _middleName = value; OnPropertyChanged(); }
        }

        private string _specialisation = "Специализация";
        public string Specialisation
        {
            get => _specialisation;
            set { _specialisation = value; OnPropertyChanged(); }
        }

        public string FullInfo => $"{Id} {Name} {LastName} {MiddleName} — {Specialisation}";

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
        public int Password { get; set; }

        public int Password2 { get; set; }

    }
}
