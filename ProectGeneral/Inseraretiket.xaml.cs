using ProectGeneral.BazaDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ProectGeneral
{
    /// <summary>
    /// Interaction logic for Inseraretiket.xaml
    /// </summary>
    public partial class Inseraretiket : Window
    {
        private readonly BancaDb baza;
        private readonly Client client;
        private Tiketu tichet; 
        public string TitluFereastra { get; set; }
        public Inseraretiket(BancaDb baza, Client client, Tiketu tichet = null)
        {
            InitializeComponent();
            this.baza = baza;
            this.client = client;

            if (tichet == null)
            {
                this.tichet = new Tiketu
                {
                    IDClient = client.IDClient,
                    DataDeschiderii = DateTime.Today,
                    Stare = "Deschis"
                };
                TitluFereastra = "Creare tichet nou";
            }
            else
            {
                this.tichet = tichet;
                TitluFereastra = "Editare tichet";
            }
            DataContext = this.tichet;
        }
        private void BtnSalveaza_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tichet.Titlu))
            {
                MessageBox.Show("Titlul este obligatoriu.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (tichet.Titlu.Length < 3)
            {
                MessageBox.Show("Titlul trebuie să conțină minim 3 caractere.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (tichet.Titlu.Length > 100)
            {
                MessageBox.Show("Titlul nu poate depăși 100 de caractere.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(tichet.Descriere))
            {
                MessageBox.Show("Descrierea este obligatorie.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (tichet.Descriere.Length < 5)
            {
                MessageBox.Show("Descrierea trebuie să conțină minim 5 caractere.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (tichet.Descriere.Length > 500)
            {
                MessageBox.Show("Descrierea nu poate depăși 500 de caractere.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(tichet.Stare))
            {
                MessageBox.Show("Starea este obligatorie.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            foreach (char c in tichet.Stare)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    MessageBox.Show("Starea trebuie să conțină doar litere.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            if (tichet.DataDeschiderii == default)
            {
                MessageBox.Show("Data deschiderii este obligatorie.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (tichet.DataDeschiderii > DateTime.Today)
            {
                MessageBox.Show("Data deschiderii nu poate fi în viitor.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (tichet.DataRezolvarii != DateTime.MinValue &&
                tichet.DataRezolvarii != default)
            {
                if (tichet.DataRezolvarii < tichet.DataDeschiderii)
                {
                    MessageBox.Show("Data rezolvării nu poate fi înainte de data deschiderii.",
                        "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            try
            {
                if (tichet.IDTiket == 0)
                {
                    baza.Tiketuri.Add(tichet);
                }
                else
                {
                    baza.Tiketuri.Update(tichet);
                }
                baza.SaveChanges();
                MessageBox.Show("Tichet salvat cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare: " + ex.Message, "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnAnuleaza_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
