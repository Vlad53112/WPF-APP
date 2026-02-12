using Microsoft.EntityFrameworkCore;
using ProectGeneral.BazaDate;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace ProectGeneral
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard : Page, INotifyPropertyChanged
    {
        public ObservableCollection<Credit> CrediteClient { get; set; } = new ObservableCollection<Credit>();
        public ObservableCollection<object> TranzactiiAfisate { get; set; } = new ObservableCollection<object>();
        public ObservableCollection<Cont> ConturiClient { get; set; } = new ObservableCollection<Cont>();

        private Cont contSelectat;
        public Cont ContSelectat
        {
            get => contSelectat;
            set
            {
                contSelectat = value;
                OnPropertyChanged();
                RefreshTranzactiiSiCredite();
            }
        }
        private readonly BancaDb baza;
        private readonly Client client;
        private string currentSortColumn = "DataTranzactiei";
        private bool isAscending = false;
        private List<object> tranzactiiBackup = new List<object>(); 
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public ICommand SelectareContCommand { get; }
        public Dashboard(BancaDb baza, Client client)
        {
            InitializeComponent();
            this.baza = baza;
            this.client = client;
            this.DataContext = this;
            var conturi = baza.Conturi
                .Where(c => c.IDClient == client.IDClient)
                .OrderBy(c => c.TipCont)
                .ToList();
            foreach (var cont in conturi)
                ConturiClient.Add(cont);
            ContSelectat = ConturiClient.FirstOrDefault();
            SelectareContCommand = new RelayCommand<Cont>(cont =>
            {
                ContSelectat = cont;
            });
            RefreshTranzactiiSiCredite();
        }
        private void RefreshTranzactiiSiCredite()
        {
            GetTranzactii();
            GetCredite();
        }
        private void GetTranzactii()
        {
            TranzactiiAfisate.Clear();
            tranzactiiBackup.Clear();
            if (ContSelectat == null) return;
            var rezultate = (from tr in baza.Tranzctile
                             join contSursa in baza.Conturi on tr.IDContSursa equals contSursa.IDCont
                             join clientSursa in baza.Clienti on contSursa.IDClient equals clientSursa.IDClient
                             join clientDest in baza.Clienti on tr.IDClientDest equals clientDest.IDClient
                             where contSursa.IDCont == ContSelectat.IDCont || tr.IDClientDest == client.IDClient
                             select new
                             {
                                 ContSursaClient = clientSursa.Nume + " " + clientSursa.Prenume,
                                 ContDestClient = clientDest.Nume + " " + clientDest.Prenume,
                                 Suma = tr.Suma,
                                 DataTranzactiei = tr.DataTranzactiei,
                                 TipTranzactie = tr.TipTranzactie,
                                 Descriere = tr.Descriere ?? "-",
                                 Moneda = tr.Moneda,
                                 EsteIntrare = tr.IDClientDest == client.IDClient
                             })
                             .OrderByDescending(x => x.DataTranzactiei)
                             .Take(15)
                             .ToList();

            foreach (var item in rezultate)
            {
                TranzactiiAfisate.Add(item);
                tranzactiiBackup.Add(item);
            }
            currentSortColumn = "DataTranzactiei";
            isAscending = false;
        }
        private void GetCredite()
        {
            CrediteClient.Clear();
            var credite = baza.Credite
                .Where(c => c.IDClient == client.IDClient)
                .OrderByDescending(c => c.DataAcordarii)
                .ToList();

            foreach (var c in credite)
                CrediteClient.Add(c);
        }
        private void GridViewColumnHeader_Click(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is GridViewColumnHeader header && header.Column != null)
            {
                string headerText = header.Content?.ToString() ?? "";
                string propertyName = GetPropertyName(headerText);
                if (string.IsNullOrEmpty(propertyName)) return;
                foreach (GridViewColumn col in ((GridView)TranzactiiListView.View).Columns)
                {
                    if (col.Header is GridViewColumnHeader h)
                        h.Tag = null;
                }
                bool sortAscending;
                if (currentSortColumn == propertyName) sortAscending = !isAscending;
                else sortAscending = false; 
                currentSortColumn = propertyName;
                isAscending = sortAscending;
                var sorted = sortAscending ? tranzactiiBackup.OrderBy(x => GetPropertyValue(x, propertyName)) : tranzactiiBackup.OrderByDescending(x => GetPropertyValue(x, propertyName));
                TranzactiiAfisate.Clear();
                foreach (var item in sorted)
                    TranzactiiAfisate.Add(item);
                if (sortAscending) header.Tag = "Ascending";
                else header.Tag = "Descending";
            }
        }
        private string GetPropertyName(string headerText)
        {
            return headerText switch
            {
                "Cont Sursa" => "ContSursaClient",
                "Cont Destinatie" => "ContDestClient",
                "Sumă" => "Suma",
                "Data" => "DataTranzactiei",
                "Tip" => "TipTranzactie",
                "Descriere" => "Descriere",
                "Moneda" => "Moneda",
                _ => ""
            };
        }
        private object GetPropertyValue(object obj, string propertyName)
        {
            var prop = obj.GetType().GetProperty(propertyName);
            if (prop != null) return prop.GetValue(obj);
            else return "";
        }
    }
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        public RelayCommand(Action<T> execute) => _execute = execute;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _execute((T)parameter);
        public event EventHandler CanExecuteChanged;
    }
}