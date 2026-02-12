using Microsoft.IdentityModel.Tokens;
using ProectGeneral.BazaDate;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Interaction logic for Tiket.xaml
    /// </summary>
    public partial class Tiket : Page, INotifyPropertyChanged
    {
        public ObservableCollection<Tiketu> ListaTikete { get; set; } = new ObservableCollection<Tiketu>();
        private readonly BancaDb baza;
        private readonly Client client;
        public ICommand SortCommand { get; }
        public Tiket(BancaDb baza, Client client)
        {
            InitializeComponent();
            this.DataContext = this;
            this.baza = baza;
            this.client = client;
            SortCommand = new RelayCommand<string>(SortByColumn);
            IncarcaTikete();
        }
        private void IncarcaTikete()
        {
            ListaTikete.Clear();
            var tichete = baza.Tiketuri
                .Where(t => t.IDClient == client.IDClient)
                .OrderByDescending(t => t.DataDeschiderii)
                .ToList();

            foreach (var t in tichete) ListaTikete.Add(t);
        }
        private void BtnSterge_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Sigur vrei să ștergi acest tichet?", "Confirmare",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var btn = sender as Button;
                var tiket = btn.Tag as Tiketu;

                baza.Tiketuri.Remove(tiket);
                baza.SaveChanges();
                ListaTikete.Remove(tiket);
            }
        }
        private void BtnActualizare_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            var tichet = btn.Tag as Tiketu;
            if (tichet == null) return;

            var f = new Inseraretiket(baza, client, tichet);
            if (f.ShowDialog() == true)
            {
                baza.SaveChanges();
                IncarcaTikete();
            }
        }
        private void BtnTichetNou_Click(object sender, RoutedEventArgs e)
        {
            var f = new Inseraretiket(baza, client);
            if (f.ShowDialog() == true)
            {
                IncarcaTikete();
            }
        }
        private void BtnFiltreaza_Click(object sender, RoutedEventArgs e)
        {
            var filtruTitlu = txtTitlu.Text.Trim().ToLower();
            var filtruDesc = txtDescriere.Text.Trim().ToLower();
            var filtruStatus = txtStatus.Text.Trim().ToLower();
            var query = baza.Tiketuri.Where(t => t.IDClient == client.IDClient);
            if (!string.IsNullOrEmpty(filtruTitlu))
                query = query.Where(t => t.Titlu.ToLower().Contains(filtruTitlu));
            if (!string.IsNullOrEmpty(filtruDesc))
                query = query.Where(t => t.Descriere.ToLower().Contains(filtruDesc));
            if (!string.IsNullOrEmpty(filtruStatus))
                query = query.Where(t => t.Stare.ToLower().Contains(filtruStatus));
            ListaTikete.Clear();
            foreach (var t in query.OrderByDescending(t => t.DataDeschiderii))
                ListaTikete.Add(t);
        }
        private bool sortAscending = true;
        private string lastSortColumn = "";
        private void SortByColumn(string column)
        {
            var list = ListaTikete.ToList();
            if (lastSortColumn == column)sortAscending = !sortAscending;
            else sortAscending = true;
            lastSortColumn = column;
            list = column switch
            {
                "IDTiket" => sortAscending ? list.OrderBy(x => x.IDTiket).ToList() : list.OrderByDescending(x => x.IDTiket).ToList(),
                "Titlu" => sortAscending ? list.OrderBy(x => x.Titlu).ToList() : list.OrderByDescending(x => x.Titlu).ToList(),
                "DataDeschiderii" => sortAscending ? list.OrderBy(x => x.DataDeschiderii).ToList() : list.OrderByDescending(x => x.DataDeschiderii).ToList(),
                _ => list
            };
            ListaTikete.Clear();
            foreach (var item in list) ListaTikete.Add(item);
        }
        public event PropertyChangedEventHandler PropertyChanged;
    }
}
