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
using LiveCharts;
using LiveCharts.Wpf;
using BusinessLogicLayer;
using DataAccesLayer;

namespace WinIQ.Forms
{
    /// <summary>
    /// Interaction logic for FrmReportChart.xaml
    /// </summary>
    public partial class FrmReportChart : Window
    {
        public FrmReportChart(List<Order> orders, int tipIndex, string tipNaziv, OrderService orderService)
        {
            InitializeComponent();
        }
    }
}
