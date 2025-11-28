using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace pr_7_ungman
{
    public class AppointmentStory : INotifyPropertyChanged
    {
        private string _LastAppointment = "";
        private int _IDDoctor = 0;
        private string _Diagnosis = "";
        private string _Recomendations = "";
        public string LastAppointment
        {
            get => _LastAppointment;
            set { _LastAppointment = value; OnPropertyChanged(); }
        }

        public int IDDoctor
        {
            get=> _IDDoctor;
            set { _IDDoctor = value; OnPropertyChanged(); }
        }
        public string Diagnosis
        {
            get => _Diagnosis;
            set { _Diagnosis = value; OnPropertyChanged(); }
        }
        public string Recomendations
        {
            get => _Recomendations;
            set { _Recomendations = value; OnPropertyChanged(); }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
