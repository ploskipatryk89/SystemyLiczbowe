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
using SystemyLiczbowe.ViewModel;

namespace SystemyLiczbowe.View
{
    /// <summary>
    /// Logika interakcji dla klasy OknoGlowne.xaml
    /// </summary>
    public partial class OknoGlowne : Window
    {
        public OknoGlowne()
        {
            InitializeComponent();
            DataContext = new OknoGlowneViewModel();

          
        }
    }
}
