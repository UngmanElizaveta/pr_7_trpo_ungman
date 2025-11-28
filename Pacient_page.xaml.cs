using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr_7_ungman
{
    /// <summary>
    /// Логика взаимодействия для Pacient_page.xaml
    /// </summary>
    public partial class Pacient_page : Page, INotifyPropertyChanged
    {
        public Doctor Doc { get; set; } = new Doctor();
        public ObservableCollection<Pacient> Pacients { get; set; } = new();

        private Pacient? _pacient;
        public Pacient? Patient
        {
            get => _pacient;
            set
            {
                _pacient = value;
                OnPropertyChanged();
            }
        }
        private int ID = 0;

        private string papka = "Pacients";
        public Pacient_page(int doctorId)
        {
            Doc.Id = doctorId;
            string fileName = $"{doctorId}.json";
            if (File.Exists(fileName))
            {
                string json = File.ReadAllText(fileName);
                var doctorr = JsonSerializer.Deserialize<Doctor>(json);
                Doc.Name = doctorr.Name;
                Doc.LastName = doctorr.LastName;
                Doc.MiddleName = doctorr.MiddleName;
                Doc.Specialisation = doctorr.Specialisation;
            }
            string[] jsonFiles = Directory.GetFiles(papka, "P*.json");

            foreach (string filePath2 in jsonFiles)
            {
                string json2 = File.ReadAllText(filePath2);
                var pacient = JsonSerializer.Deserialize<Pacient>(json2);

                if (pacient == null) continue;

                Pacients.Add(pacient);
            }
            //Pacients.Add(new Pacient()
            //{
            //    //Id = ID.Pacient,
            //    Name = "Иван",
            //});
            InitializeComponent();
            DataContext = this;

        }

        private void Sozd(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Add_pacient());
        }

        private void Prinim(object sender, RoutedEventArgs e)
        {
            if (Patient == null)
            {
                MessageBox.Show("Пациент не выбран");
                return;
            }
            else
            {
                int id = Patient.Id;
                string name = Patient.Name;
                string lastName = Patient.LastName;
                string middleName = Patient.MiddleName;
                string birthday = Patient.Birthday;
                string phoneNumber = Patient.PhoneNumber;
                ObservableCollection<AppointmentStory> appointmentStories = Patient.AppointmentStories;
                NavigationService.Navigate(new Priem(id, name, lastName, middleName, birthday, phoneNumber, appointmentStories, ID));
            }

        }

        private void Izmenit(object sender, RoutedEventArgs e)
        {
            int id = Patient.Id;
            string name = Patient.Name;
            string lastName = Patient.LastName;
            string middleName = Patient.MiddleName;
            string birthday = Patient.Birthday;
            string phoneNumber = Patient.PhoneNumber;
            ObservableCollection<AppointmentStory> appointmentStories = Patient.AppointmentStories;
            NavigationService.Navigate(new Izm_pacient(id, name, lastName, middleName, birthday, phoneNumber, appointmentStories, ID));
        }

        private void Nazad(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
