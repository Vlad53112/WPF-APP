using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ProectGeneral.BazaDate;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ProectGeneral
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly ServiceProvider serviceProvider;
        public App()
        {
            ServiceCollection services = new ServiceCollection();
            services.AddDbContext<BancaDb>(options =>
            {
                options.UseSqlite("Data Source = Product.db");
            });
            services.AddSingleton<MainWindow>();
            serviceProvider = services.BuildServiceProvider();
        }
        private void OnStartup(object s, StartupEventArgs e)
        {
            var mainWindow = serviceProvider.GetService<MainWindow>();
            mainWindow.Show();
        }
    }
    public class LuniRamaseConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int perioadaTotala)
            {
                var luniTrecute = (int)((DateTime.Today - DateTime.Today.AddMonths(-perioadaTotala)).TotalDays / 30.44);
                var luniRamase = Math.Max(0, perioadaTotala - luniTrecute);

                if (parameter?.ToString() == "color")
                {
                    if (luniRamase == 0) return Brushes.Gray;
                    if (luniRamase <= 6) return Brushes.OrangeRed;
                    return Brushes.LightGreen;
                }

                return luniRamase.ToString();
            }
            return "0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

}
