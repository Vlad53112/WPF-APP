using ProectGeneral.BazaDate;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProectGeneral
{
    public partial class MainWindow : Window
    {
        BancaDb baza;
        public MainWindow(BancaDb baza)
        {
            InitializeComponent();
            this.baza = baza;
        }

        private void UsernameTextBox1_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(UsernameTextBox1.Text)) PlaceholderText1.Visibility = Visibility.Visible;
            else PlaceholderText1.Visibility = Visibility.Hidden;
        }

        private void PasswordTextBox1_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(PasswordTextBox1.Text)) PlaceholderText2.Visibility = Visibility.Visible;
            else PlaceholderText2.Visibility = Visibility.Hidden;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string email = UsernameTextBox1.Text.Trim();
            string parola = PasswordTextBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(parola))
            {
                MessageBox.Show("Introduceți email și parolă!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var client = baza.Clienti.FirstOrDefault(c => c.Email == email && c.Parola == parola);
            if (client == null)
            {
                MessageBox.Show("Email sau parolă incorectă!", "Autentificare eșuată",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                Principala p = new Principala(baza, client);
                this.Hide();
                p.ShowDialog();
                this.Close();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var client = baza.Clienti.FirstOrDefault(c => c.Email == "andrei.popescu@mail.com" && c.Parola == "123456");
            Principala p = new Principala(baza, client);
            this.Hide();
            p.ShowDialog();
            this.Close();
        }
    }
}