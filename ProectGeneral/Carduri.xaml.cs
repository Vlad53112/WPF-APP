using ProectGeneral.BazaDate;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProectGeneral
{
    /// <summary>
    /// Interaction logic for Carduri.xaml
    /// </summary>
    public partial class Carduri : Page
    {
        public ObservableCollection<Card> ListaCarduri { get; set; } = new();
        BancaDb baza;
        Client client;
        public Carduri(BancaDb baza, Client client)
        {
            InitializeComponent();
            this.DataContext = this;
            this.baza = baza;
            this.client = client;
            var carduri = baza.Carduri
                .Where(c => baza.Conturi.Any(cont => cont.IDCont == c.IDCont && cont.IDClient == client.IDClient))
                .ToList();
            foreach (var c in carduri)
                ListaCarduri.Add(c);
        }
        private void BlocheazaCard_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Card card)
            {
                var rezultat = MessageBox.Show(
                    $"Ești sigur că vrei să blochezi cardul terminat în •••• {card.NrCard:0000}?\n\nAceastă acțiune este ireversibilă.",
                    "Blocare card",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No);
                if (rezultat == MessageBoxResult.Yes)
                {
                    try
                    {
                        baza.Carduri.Remove(card);
                        baza.SaveChanges();
                        ListaCarduri.Remove(card);
                        MessageBox.Show("Cardul a fost blocat și eliminat cu succes!",
                                       "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la blocarea cardului:\n" + ex.Message,
                                       "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void SolicitButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new SolicitCard(baza, client);
            if (window.ShowDialog() == true)
            {
                var carduri = baza.Carduri
                .Where(c => baza.Conturi.Any(cont => cont.IDCont == c.IDCont && cont.IDClient == client.IDClient))
                .ToList();
                ListaCarduri.Clear();
                foreach (var c in carduri)
                    ListaCarduri.Add(c);
            }
        }
    }
}
