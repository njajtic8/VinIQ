using DataAccesLayer;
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

namespace WinIQ.Forms
{
    /// <summary>
    /// Interaction logic for FrmWineDetails.xaml
    /// </summary>
    public partial class FrmWineDetails : Window
    {
        public FrmWineDetails(Wine wine)
        {
            InitializeComponent();
            txtName.Text = wine.Name;
            txtSort.Text = wine.Sort;
            txtPrice.Text = wine.Price.ToString();
            txtYear.Text = wine.VintageYear.ToString();

        }
    }
}
