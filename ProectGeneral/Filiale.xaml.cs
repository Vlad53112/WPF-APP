using ProectGeneral.BazaDate;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ProectGeneral
{
    public partial class Filiale : Page
    {
        public ObservableCollection<Filiala> ListaFiliale { get; set; } = new();
        private readonly ObservableCollection<Filiala> toateFilialele = new();
        private readonly BancaDb baza;
        private readonly Client client;
        public Filiale(BancaDb baza, Client client)
        {
            InitializeComponent();
            this.baza = baza;
            this.client = client;
            this.DataContext = this;

            IncarcaFilialeCuAdresa();
        }
        private void IncarcaFilialeCuAdresa()
        {
            var filiale = baza.Filiale
                .Include(f => f.AdresaFiliala)
                .OrderBy(f => f.Denumire)
                .ToList();

            toateFilialele.Clear();
            ListaFiliale.Clear();
            foreach (var f in filiale)
            {
                toateFilialele.Add(f);
                ListaFiliale.Add(f);
            }
        }
        private void Filtru_TextChanged(object sender, TextChangedEventArgs e)
        {
            AplicareFiltru();
        }
        private void BtnCauta_Click(object sender, RoutedEventArgs e)
        {
            AplicareFiltru();
        }
        private void AplicareFiltru()
        {
            string denumire = TxtDenumire?.Text.Trim() ?? "";
            string adresaCautata = TxtAdresa?.Text.Trim() ?? "";

            var rezultate = toateFilialele.AsEnumerable();

            if (!string.IsNullOrEmpty(denumire))
                rezultate = rezultate.Where(f =>
                    f.Denumire?.Contains(denumire, StringComparison.OrdinalIgnoreCase) == true);

            if (!string.IsNullOrEmpty(adresaCautata))
            {
                rezultate = rezultate.Where(f =>
                {
                    if (f.AdresaFiliala == null) return false;
                    string adresaCompleta = $"{f.AdresaFiliala.Oras} {f.AdresaFiliala.Strada} {f.AdresaFiliala.NrBloc}".ToLower();
                    return adresaCompleta.Contains(adresaCautata.ToLower());
                });
            }
            ListaFiliale.Clear();
            foreach (var f in rezultate)
                ListaFiliale.Add(f);
        }
        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}