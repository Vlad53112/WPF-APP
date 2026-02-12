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
using ProectGeneral.BazaDate;

namespace ProectGeneral.BazaDate
{
    /// <summary>
    /// Interaction logic for SolicitCard.xaml
    /// </summary>
    public partial class SolicitCard : Window
    {
        private readonly BancaDb baza;
        private readonly Client client;
        private Card cardNou;
        public SolicitCard(BancaDb baza, Client client)
        {
            InitializeComponent();
            this.baza = baza ?? throw new ArgumentNullException(nameof(baza));
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            ConturiClient = baza.Conturi
                .Where(c => c.IDClient == client.IDClient)
                .ToList();
            cardNou = new Card();
            DataContext = this;
        }
        public System.Collections.IList ConturiClient { get; }
        public Cont ContSelectat { get; set; }

        public string NrCard
        {
            get => cardNou.NrCard;
            set => cardNou.NrCard = value?.Trim();
        }
        public string ExpirareCard
        {
            get => cardNou.ExpirareCard;
            set => cardNou.ExpirareCard = value?.Trim();
        }
        public string CVV
        {
            get => cardNou.CVV;
            set => cardNou.CVV = value?.Trim();
        }
        public string TipCardSelectat
        {
            get => cardNou.TipCard;
            set => cardNou.TipCard = value;
        }
        private void BtnSalveaza_Click(object sender, RoutedEventArgs e)
        {
            if (ContSelectat == null)
            {
                MessageBox.Show("Selectează un cont!", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(NrCard) || NrCard.Length != 16 || !NrCard.All(char.IsDigit))
            {
                MessageBox.Show("Numărul cardului trebuie să aibă exact 16 cifre!", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(ExpirareCard) || ExpirareCard.Length != 5 || ExpirareCard[2] != '/')
            {
                MessageBox.Show("Format expirare invalid! Folosește MM/YY, ex: 12/27.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(CVV) || CVV.Length != 3 || !CVV.All(char.IsDigit))
            {
                MessageBox.Show("CVV trebuie să aibă exact 3 cifre!", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(TipCardSelectat))
            {
                MessageBox.Show("Selectează tipul cardului!", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                cardNou.IDCont = ContSelectat.IDCont;
                baza.Carduri.Add(cardNou);
                baza.SaveChanges();
                MessageBox.Show("Cardul a fost emis cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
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
