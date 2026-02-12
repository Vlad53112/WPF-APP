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
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProectGeneral
{
    /// <summary>
    /// Interaction logic for Principala.xaml
    /// </summary>
    public partial class Principala : Window
    {
        BancaDb baza;
        Client client;
        private readonly LinearGradientBrush SelectedBrush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1)
        };
        public Principala(BancaDb baza, Client client)
        {
            InitializeComponent();
            PaginaDashboard.Navigate(new Dashboard(baza, client));
            this.baza = baza;
            this.client = client;
            SelectedBrush.GradientStops.Add(new GradientStop(Color.FromRgb(3, 41, 60), 0.0));
            SelectedBrush.GradientStops.Add(new GradientStop(Color.FromRgb(4, 52, 65), 1.0));
            DashboardBorder.Background = SelectedBrush;
        }

        private void MeniuButton_Click(object sender, RoutedEventArgs e)
        {
            DashboardBorder.Background = Brushes.Transparent;
            CrediteBorder.Background = Brushes.Transparent;
            CarduriBorder.Background = Brushes.Transparent;
            FilialeBorder.Background = Brushes.Transparent;
            TiketBorder.Background = Brushes.Transparent;
            Button clickedButton = sender as Button;
            Border parentBorder = clickedButton.Parent as Border;
            parentBorder.Background = SelectedBrush;
            if (parentBorder == DashboardBorder)
            {
                PaginaDashboard.Navigate(new Dashboard(baza, client));
            }
            else if (parentBorder == CrediteBorder)
            {
                PaginaDashboard.Navigate(new Credite(baza, client));
            }
            else if (parentBorder == CarduriBorder)
            {
                PaginaDashboard.Navigate(new Carduri(baza, client));
            }
            else if (parentBorder == FilialeBorder)
            {
                PaginaDashboard.Navigate(new Filiale(baza, client));
            }
            else if (parentBorder == TiketBorder)
            {
                PaginaDashboard.Navigate(new Tiket(baza, client));
            }
        }
    }
}
