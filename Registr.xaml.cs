using Microsoft.Win32;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для Registr.xaml
    /// </summary>
    public partial class Registr : Page
    {
        public Doctor regist;
        public Registr()
        {
            InitializeComponent();
            regist = new Doctor();
            Panel_1.DataContext = regist;
        }
        private bool NullStr()
        {

            if (regist.LastName == null)
            {
                MessageBox.Show("Поле 'ID' обязательно для заполнения.");
                return false;
            }
            if (regist.Name == null)
            {
                MessageBox.Show("Поле 'Name' обязательно для заполнения.");
                return false;
            }
            if (regist.MiddleName == null)
            {
                MessageBox.Show("Поле 'MiddleName' обязательно для заполнения.");
                return false;
            }
            if (regist.Specialisation == null)
            {
                MessageBox.Show("Поле 'Specialisation' обязательно для заполнения.");
                return false;
            }
            if (regist.Password == 0)
            {
                MessageBox.Show("Поле 'Password' обязательно для заполнения.");
                return false;
            }
            if (regist.Password2 == 0)
            {
                MessageBox.Show("Поле 'Password2' обязательно для заполнения.");
                return false;
            }
            if (regist.Password != regist.Password2)
            {
                MessageBox.Show("Пароли не совпадают!!!");
                return false;
            }
            return true;
        }
        private void FileDoc(Doctor savefile)
        {
            try
            {
                var jsonString = JsonSerializer.Serialize(savefile);
                string fileName = $"{savefile.Id}.json";
                File.WriteAllText(fileName, jsonString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}");
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            regist.Id = random.Next(10000, 100000);
            if (!NullStr())
                return;
            FileDoc(regist);
            var jsonString = JsonSerializer.Serialize(regist);
            var newDoctor = JsonSerializer.Deserialize<Doctor>(jsonString);
            MessageBox.Show($"Вы зарегистировались-{newDoctor.Name} {newDoctor.LastName} {newDoctor.MiddleName} {newDoctor.Specialisation}");
            MessageBox.Show($"Ваш ID-{newDoctor.Id}");
            NavigationService.Navigate(new Vhod());

        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
