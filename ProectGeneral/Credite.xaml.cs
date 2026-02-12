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
    /// Interaction logic for Credite.xaml
    /// </summary>
    public partial class Credite : Page
    {
        public ObservableCollection<Credit> ListaCredite { get; set; } = new();
        public ObservableCollection<Credit> ToateCreditele { get; set; } = new();
        BancaDb baza;
        Client client;
        public Credite(BancaDb baza, Client client)
        {
            InitializeComponent();
            this.DataContext = this;
            this.baza = baza;
            this.client = client;
            var credite = baza.Credite
                .Where(c => c.IDClient == client.IDClient)
                .OrderByDescending(c => c.DataAcordarii)
                .ToList();
            foreach (var credit in credite)
            {
                ListaCredite.Add(credit);
                ToateCreditele.Add(credit);
            }
        }
        private void BtnCauta_Click(object sender, RoutedEventArgs e)
        {
            AplicareFiltru();
        }
        private void AplicareFiltru()
        {
            var tip = TxtTip.Text.Trim();
            var sumaText = TxtSuma.Text.Trim();
            var perioadaText = TxtPerioada.Text.Trim();
            var rezultate = ToateCreditele.AsEnumerable();
            if (!string.IsNullOrEmpty(tip))
            {
                rezultate = rezultate.Where(c =>
                    c.TipCredit?.IndexOf(tip, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (decimal.TryParse(sumaText, out decimal sumaCautata))
            {
                rezultate = rezultate.Where(c => c.Suma >= sumaCautata);
            }
            else if (!string.IsNullOrEmpty(sumaText))
            {
                rezultate = rezultate.Where(c => c.Suma == 0);
            }
            if (int.TryParse(perioadaText, out int perioadaCautata))
            {
                rezultate = rezultate.Where(c => c.Perioada >= perioadaCautata);
            }
            else if (!string.IsNullOrEmpty(perioadaText))
            {
                rezultate = rezultate.Where(c => c.Perioada == 0);
            }
            ListaCredite.Clear();
            foreach (var credit in rezultate)
            {
                ListaCredite.Add(credit);
            }
        }
        private void ButtonSolicit_Click(object sender, RoutedEventArgs e)
        {
            var window = new SolicitCredit(baza, client);
            if (window.ShowDialog() == true)
            {
                var credite = baza.Credite
                .Where(c => c.IDClient == client.IDClient)
                .OrderByDescending(c => c.DataAcordarii)
                .ToList();
                ListaCredite.Clear();
                foreach (var credit in credite)
                {
                    ListaCredite.Add(credit);
                    ToateCreditele.Add(credit);
                }
            }
        }
    }
}
