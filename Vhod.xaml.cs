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
    /// Логика взаимодействия для Vhod.xaml
    /// </summary>
    public partial class Vhod : Page
    {
        public Doctor vhodd;
        public Vhod()
        {
            InitializeComponent();
            vhodd = new Doctor();
            vhod.DataContext = vhodd;
        }
        private bool NullStr2()
        {
            if (vhodd.Id == 0)
            {
                MessageBox.Show("Поле 'ID' обязательно для заполнения.");
                return false;
            }
            if (vhodd.Password == 0)
            {
                MessageBox.Show("Поле 'Password' обязательно для заполнения.");
                return false;
            }
            return true;
        }
        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            if (!NullStr2())
                return;
            string fileName = $"{vhodd.Id}.json";
            if (!File.Exists(fileName))
            {
                MessageBox.Show($"Нет такого доктора с ID= {vhodd.Id}");
                return;
            }
            string jsonString = File.ReadAllText(fileName);
            var newDoctor = JsonSerializer.Deserialize<Doctor>(jsonString);
            if (newDoctor.Password != vhodd.Password)
            {
                MessageBox.Show("Неверный пароль.");
                return;
            }
            else
            {
                MessageBox.Show($"Вы вошли-{newDoctor.Id}");
                NavigationService.Navigate(new Pacient_page(vhodd.Id));
            }
        }

        private void Reg(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registr());
        }
    }
}
