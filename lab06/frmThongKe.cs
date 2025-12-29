using System;
using System.Linq;
using System.Windows.Forms;
using BLL.service;
using System.Windows.Forms.DataVisualization.Charting;

namespace lab06
{
    public partial class frmThongKe : Form
    {
        private Sachservice sachService = new Sachservice();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            LoadChart();
        }

        private void LoadChart()
        {
            var list = sachService.GetAll();
            
            // Stats by Year (Column Chart)
            var statsByYear = list.GroupBy(s => s.NamXB)
                                  .Select(g => new { Nam = g.Key, Count = g.Count() })
                                  .OrderBy(x => x.Nam)
                                  .ToList();

            chart1.Series.Clear();
            Series series = new Series("Sách theo Năm");
            series.ChartType = SeriesChartType.Column;
            
            foreach(var item in statsByYear)
            {
                series.Points.AddXY(item.Nam, item.Count);
            }
            chart1.Series.Add(series);
            chart1.ChartAreas[0].AxisX.Title = "Năm Xuất Bản";
            chart1.ChartAreas[0].AxisY.Title = "Số Lượng";
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
