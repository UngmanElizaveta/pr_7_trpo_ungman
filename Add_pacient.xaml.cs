using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Numerics;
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
    /// Логика взаимодействия для Add_pacient.xaml
    /// </summary>
    public partial class Add_pacient : Page
    {
        public ObservableCollection<Pacient> pac { get; set; } = new();
        public Pacient dobavl;
        private string papka = "Pacients";
        public Add_pacient()
        {
            InitializeComponent();
            dobavl = new Pacient();
            dobavv.DataContext = dobavl;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        private bool NullStr3()
        {
            if (dobavl.Name == null)
            {
                MessageBox.Show("Поле 'Name' обязательно для заполнения.");
                return false;
            }
            if (dobavl.LastName == null)
            {
                MessageBox.Show("Поле 'LastName' обязательно для заполнения.");
                return false;
            }
            if (dobavl.MiddleName == null)
            {
                MessageBox.Show("Поле 'MiddleName' обязательно для заполнения.");
                return false;
            }
            if (dobavl.PhoneNumber == null)
            {
                MessageBox.Show("Поле 'PhoneNumber' обязательно для заполнения.");
                return false;
            }
            return true;
        }
        private void FilePacient(Pacient savefile2)
        {
            try
            {
                var jsonString = JsonSerializer.Serialize(new Pacient { Id = savefile2.Id, Name = savefile2.Name, LastName = savefile2.LastName, MiddleName = savefile2.MiddleName, Birthday = savefile2.Birthday, PhoneNumber = savefile2.PhoneNumber });
                //string fileName = $"P_{savefile2.Id}.json";
                string fileName = System.IO.Path.Combine(papka, $"P_{savefile2.Id}.json");
                File.WriteAllText(fileName, jsonString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}");
            }
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            dobavl.Id = random.Next(1000000, 10000000);
            if (!NullStr3())
                return;
            FilePacient(dobavl);
            var jsonString = JsonSerializer.Serialize(dobavl);
            var newPacient = JsonSerializer.Deserialize<Pacient>(jsonString);
            MessageBox.Show($"Вы добавили пациента-{newPacient.Name} {newPacient.LastName} {newPacient.MiddleName} {newPacient.Birthday}");
            MessageBox.Show($"ID Пациента-{newPacient.Id}");
        }
    }
}
