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
    /// Interaction logic for SolicitCredit.xaml
    /// </summary>
    public partial class SolicitCredit : Window
    {
        private readonly BancaDb baza;
        private readonly Client client;
        private Credit credit;
        public SolicitCredit(BancaDb baza, Client client)
        {
            InitializeComponent();
            DataContext = this;
            this.baza = baza;
            this.client = client;
            this.credit = new Credit
            {
                IDClient = client.IDClient,
                DataAcordarii = DateTime.Today
            };
            DataContext = credit;
        }
        private void BtnSalveaza_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbTipCredit.Text))
            {
                MessageBox.Show("Te rog selectează tipul creditului.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(txtSuma.Text.Replace(".", "").Replace(",", "."), out decimal suma) || suma <= 0)
            {
                MessageBox.Show("Introdu o sumă validă.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtPerioada.Text, out int perioada) || perioada <= 0 || perioada > 600)
            {
                MessageBox.Show("Perioada trebuie să fie între 1 și 600 luni.", "Validare", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            credit.TipCredit = cmbTipCredit.Text.Trim();
            credit.Suma = suma;
            credit.Perioada = perioada;
            credit.DataAcordarii = dpDataAcordarii.SelectedDate ?? DateTime.Today;
            try
            {
                baza.Credite.Add(credit);
                baza.SaveChanges();
                MessageBox.Show("Creditul a fost adăugat cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvarea creditului: " + ex.Message, "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnAnuleaza_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
