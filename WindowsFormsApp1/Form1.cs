using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public System.Windows.Forms.Timer timer1;

        private Dictionary<string, Color> degerColorMapping = new Dictionary<string, Color>()
        {
            { "SPO2", Color.Blue },
            { "HR", Color.Red },
            { "RR", Color.Green },   
            { "NBIPMIN", Color.White },
            { "NBIPDIA", Color.Violet },
            { "NBIPSYS", Color.Turquoise },
        };

        public Form1()
        {
            InitializeComponent();
        }

        string connectStr = "User Id=AYTAM;Password=16@H8t;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=10.35.128.10)(PORT=1521))(CONNECT_DATA=(SID=tiredb)));";

        string A1query = @"SELECT VC.YB_ADI, V.*  
            FROM VENTI2 V, VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO = VC.YATAK_NO  
            AND V.CIHAZ_TYPE = 1
            AND V.ODAYATAKNO = 'A-1'
            AND V.TRANS_DATE_TIME BETWEEN sysdate - interval '120' MINUTE AND sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME DESC";

        string A2query = @"SELECT VC.YB_ADI, V.*  
            FROM VENTI2 V, VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO = VC.YATAK_NO  
            AND V.CIHAZ_TYPE = 1
            AND V.ODAYATAKNO = 'A-2'
            AND V.TRANS_DATE_TIME BETWEEN sysdate - interval '120' MINUTE AND sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME DESC";

        string A3query = @"SELECT VC.YB_ADI, V.*  
            FROM VENTI2 V, VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO = VC.YATAK_NO  
            AND V.CIHAZ_TYPE = 1
            AND V.ODAYATAKNO = 'A-3'
            AND V.TRANS_DATE_TIME BETWEEN sysdate - interval '120' MINUTE AND sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME DESC";

        string A4query = @"SELECT VC.YB_ADI, V.*  
            FROM VENTI2 V, VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO = VC.YATAK_NO  
            AND V.CIHAZ_TYPE = 1
            AND V.ODAYATAKNO = 'A-4'
            AND V.TRANS_DATE_TIME BETWEEN sysdate - interval '120' MINUTE AND sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME DESC";

        private void Form1_Load(object sender, EventArgs e)
        {
            DefSeriesDel(A4_chart);
            DefSeriesDel(A2_chart);
            DefSeriesDel(A3_chart);
            DefSeriesDel(A1_chart);

            timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 5000;  
            timer1.Tick += Timer1_Tick;
            timer1.Start();

            _ = TimerCalistirAsync();
        }

        private async void Timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();  
            await TimerCalistirAsync();
            timer1.Start(); 
        }

        public async Task TimerCalistirAsync()
        {
            using (OracleConnection con1 = new OracleConnection(connectStr))
            {
                try
                {
                    await con1.OpenAsync();

                    var dt_a1 = await DatasAsync(con1, A1query);
                    var dt_a2 = await DatasAsync(con1, A2query);
                    var dt_a3 = await DatasAsync(con1, A3query);
                    var dt_a4 = await DatasAsync(con1, A4query);

                    ChartSeries(dt_a1, A1_chart, Color.Red);
                    ChartSeries(dt_a2, A2_chart, Color.Green);
                    ChartSeries(dt_a3, A3_chart, Color.Blue);
                    ChartSeries(dt_a4, A1_chart, Color.Orange);
                    Titles(dt_a1, A1_chart);
                    Titles(dt_a2, A2_chart);
                    Titles(dt_a3, A3_chart);
                    Titles(dt_a4, A1_chart);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private async Task<DataTable> DatasAsync(OracleConnection con, string query)
        {
            using (var command = new OracleCommand(query, con))
            {
                try
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var dt = new DataTable();
                        await Task.Run(() => dt.Load(reader)); 
                        return dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri Çağırma Hatası: " + ex.Message);
                    return null;
                }
            }
        }

        private void ChartSeries(DataTable dt, Chart chart, Color color)
        {
            var seriesDict = new Dictionary<string, Series>();

            chart.ChartAreas[0].AxisY.Minimum = 60;
            chart.ChartAreas[0].AxisY.Maximum = 170;

            foreach (DataRow row in dt.Rows)
            {
                string deger = row["DEGER"].ToString();
                if (double.TryParse(row["SONUC"].ToString(), out double sonucValue))
                {
                    Color seriesColor = degerColorMapping.ContainsKey(deger) ? degerColorMapping[deger] : Color.Gray;
                    Series series;
                    if (chart.Series.IndexOf(deger) == -1)
                    {
                        series = new Series(deger)
                        {
                            ChartType = SeriesChartType.Line,
                            Color = seriesColor,
                            BorderWidth = 2
                        };
                        chart.Series.Add(series);
                    }
                    else
                    {
                        series = chart.Series[deger];
                    }

                    series.Points.AddY(sonucValue);
                }
            }
            foreach (var series in chart.Series)
            {
                while (series.Points.Count > 100)
                {
                    series.Points.RemoveAt(0); 
                }
            }
        }
        private void DefSeriesDel(Chart chart)
        {
            if (chart.Series.Count == 1 && chart.Series[0].Name == "Series1")
            {
                chart.Series.Clear();
            }
        }
        public void Titles(DataTable dt, Chart chart)
        {
            if (dt.Rows.Count > 0 && chart.Titles.Count == 0)
            {
                chart.Titles.Clear();
                DataRow row = dt.Rows[0];
                string deger = row["ODAYATAKNO"].ToString();
                string protokol = row["PROTOKOL"].ToString();
                Title title = new Title
                {
                    Text = $"Yatak : {deger} , Protokol : {protokol}",
                    ForeColor = Color.White,
                    BackColor = Color.Black,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Alignment = ContentAlignment.TopLeft,
                };
                chart.Titles.Add(title);
            }
        }
        private void A1_chart_Click(object sender, EventArgs e)
        {

        }

        private void A2_chart_Click(object sender, EventArgs e)
        {

        }
    }
}
