using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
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
    /// Логика взаимодействия для Izm_pacient.xaml
    /// </summary>
    public partial class Izm_pacient : Page
    {
        private Doctor currentDoc = new Doctor();
        private Pacient currentPacient;

        public Izm_pacient(int idPat, string name, string lastName, string middlename, string birthday, string phoneNumber, ObservableCollection<AppointmentStory> appointmentStories, int id)
        {
            currentPacient = new Pacient();
            currentPacient.Id = idPat;
            currentPacient.Name = name;
            currentPacient.LastName = lastName;
            currentPacient.MiddleName = middlename;
            currentPacient.Birthday = birthday;
            currentPacient.PhoneNumber = phoneNumber;
            currentPacient.AppointmentStories = appointmentStories;
            currentDoc.Id = id;
            if (appointmentStories.Count > 0)
            {
                var last = appointmentStories[^1];
                LastAppointment = DateTime.Parse(last.LastAppointment);
                Diagnosis = last.Diagnosis;
                Recomendations = last.Recomendations;
            }
            InitializeComponent();
            DataContext = this;
        }
        public string LastName
        {
            get => currentPacient.LastName;
            set
            {
                if (currentPacient.LastName != value)
                {
                    currentPacient.LastName = value;
                    OnPropertyChanged();
                }
            }
        }
        private DateTime _birthday;
        public string Birthday
        {
            get => _birthday.ToString("yyyy-MM-dd");
            set
            {
                if (currentPacient.Birthday != value)
                {
                    currentPacient.Birthday = value;
                    OnPropertyChanged();
                }
            }
        }

        public string PhoneNumber
        {
            get => currentPacient.PhoneNumber;
            set
            {
                if (currentPacient.PhoneNumber != value)
                {
                    currentPacient.PhoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime? LastAppointment
        {
            get => _date;
            set
            {
                _date = value;
                OnPropertyChanged();
            }
        }
        public string Diagnosis
        {
            get => _diagnosis;
            set
            {
                _diagnosis = value;
                OnPropertyChanged();
            }
        }
        public string Recomendations
        {
            get => _recomendations;
            set
            {
                _recomendations = value;
                OnPropertyChanged();
            }
        }

        private DateTime? _date = null;
        private string _diagnosis = string.Empty;
        private string _recomendations = string.Empty;

        private void Button_Izmm(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Diagnosis) || string.IsNullOrWhiteSpace(Recomendations))
                {
                    MessageBox.Show("Заполните все поля для сохранения!");
                    return;
                }

                currentPacient.LastName = LastName;
                currentPacient.Birthday = Birthday;
                currentPacient.PhoneNumber = PhoneNumber;

                var story = new AppointmentStory
                {
                    LastAppointment = LastAppointment?.ToString("yyyy-MM-dd") ?? string.Empty,
                    IDDoctor = currentDoc.Id,
                    Diagnosis = Diagnosis,
                    Recomendations = Recomendations
                };

                currentPacient.AppointmentStories.Add(story);
                string json = JsonSerializer.Serialize(currentPacient, new JsonSerializerOptions { WriteIndented = true });
                string fileName = $"P_{currentPacient.Id}.json";
                string filePath = System.IO.Path.Combine("Pacient", fileName);
                Directory.CreateDirectory("Pacient");
                File.WriteAllText(filePath, json);

                MessageBox.Show("Изменения сохранены успешно!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void Button_Sbros(object sender, RoutedEventArgs e)
        {
            Diagnosis = string.Empty;
            Recomendations = string.Empty;
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        private void Button_Nazad(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
