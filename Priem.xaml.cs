using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr_7_ungman
{
    /// <summary>
    /// Логика взаимодействия для Priem.xaml
    /// </summary>
    public partial class Priem : Page
    {
        private Pacient pac;
        private int ID = 0;
        public Priem(int idPat, string name, string lastName, string middlename, string birthday, string phoneNumber, ObservableCollection<AppointmentStory> appointmentStories, int id)
        {
            pac = new Pacient();
            pac.Id = idPat;
            pac.Name = name;
            pac.LastName = lastName;
            pac.MiddleName = middlename;
            pac.Birthday = birthday;
            pac.PhoneNumber = phoneNumber;
            pac.AppointmentStories = appointmentStories;
            InitializeComponent();
            DataContext = pac;
            Prinim.DataContext = pac;
            ID = id;
            var bindingExpression = GetBindingExpression(DataContextProperty);
            bindingExpression?.UpdateTarget();
        }


        private void Izmen(object sender, RoutedEventArgs e)
        {
            string fileName = $"{ID}.json";
            if (!File.Exists(fileName)) return;

            string jsonString = File.ReadAllText(fileName);
            var newDoctor = JsonSerializer.Deserialize<Doctor>(jsonString);
            var strIzm = new Izm_pacient(
                pac.Id,
                pac.Name,
                pac.LastName,
                pac.MiddleName,
                pac.Birthday,
                pac.PhoneNumber,
                pac.AppointmentStories,
                newDoctor.Id
            );
            NavigationService.Navigate(strIzm);
        }

        private void Nazad(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

     
    }

}
