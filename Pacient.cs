using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace pr_7_ungman
{
    public class Pacient : INotifyPropertyChanged
    {
        private int _id = 0;
        private string _name = "";
        private string _lastName = "";
        private string _middleName = "";
        private string _birthday;
        private string _phoneNumber = "";
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }
        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }
        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }
        public int Age
        {
            get
            {
                var birthDate = DateTime.Parse(_birthday).Date;
                var today = DateTime.Today;
                var age = today.Year - birthDate.Year;
                if (birthDate > today.AddYears(-age))
                {
                    age--;
                }

                return age;
            }
        }

        public string Eighteen
        {
            get
            {
                return Age >= 18 ? "совершеннолетний" : "несовершеннолетний";
            }
        }
        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (_phoneNumber != value)
                {
                    _phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        private ObservableCollection<AppointmentStory> _appointmentStories = new();
        public ObservableCollection<AppointmentStory> AppointmentStories
        {
            get => _appointmentStories;
            set
            {
                if (_appointmentStories != value)
                {
                    _appointmentStories = value;
                    OnPropertyChanged();
                }
            }
        }
        public string PosledDay
        {
            get
            {
                if (AppointmentStories.Count == 0)
                {
                    return "Первый приём";
                }
                var lastAppointmentStr = AppointmentStories.Last().LastAppointment;
                DateTime lastDate = DateTime.Parse(lastAppointmentStr);
                int days = (int)(DateTime.Now - lastDate).TotalDays;

                return $"{days} дней с последнего приёма";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
