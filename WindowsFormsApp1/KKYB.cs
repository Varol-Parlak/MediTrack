using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp1
{
    public partial class KKYB : Form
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
        string connectStr = "User Id=AYTAM;Password=16@H8t;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=10.35.128.10)(PORT=1521))(CONNECT_DATA=(SID=tiredb)));";

        string K_1query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='K-1'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string K_2query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='K-2'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string K_3query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='K-3'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string K_4query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='K-4'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string K_5query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='K-5'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string K_6query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='K-6'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";

        public KKYB()
        {
            InitializeComponent();
        }

        private void KKYB_Load(object sender, EventArgs e)
        {
            DefSeriesDel(K_1);
            DefSeriesDel(K_2);
            DefSeriesDel(K_3);
            DefSeriesDel(K_4);
            DefSeriesDel(K_5);
            DefSeriesDel(K_6);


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

                    var dt_k1 = await DatasAsync(con1, K_1query);
                    var dt_k2 = await DatasAsync(con1, K_2query);
                    var dt_k3 = await DatasAsync(con1, K_3query);
                    var dt_k4 = await DatasAsync(con1, K_4query);
                    var dt_k5 = await DatasAsync(con1, K_5query);
                    var dt_k6 = await DatasAsync(con1, K_6query);

                    ChartSeries(dt_k1, K_1, Color.Red);
                    ChartSeries(dt_k2, K_2, Color.Green);
                    ChartSeries(dt_k3, K_3, Color.Blue);
                    ChartSeries(dt_k4, K_4, Color.Orange);
                    ChartSeries(dt_k5, K_5, Color.Red);
                    ChartSeries(dt_k6, K_6, Color.Green);
                        
                    Titles(dt_k1, K_1);
                    Titles(dt_k2, K_2);
                    Titles(dt_k3, K_3);
                    Titles(dt_k4, K_4);
                    Titles(dt_k5, K_5);
                    Titles(dt_k6, K_6);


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

            chart.ChartAreas[0].AxisY.Minimum = 50;
            chart.ChartAreas[0].AxisY.Maximum = 200;
            if (chart.Legends.Count > 0)
            {
                foreach (var legend in chart.Legends)
                {
                    legend.Font = new Font(legend.Font.FontFamily, 7, legend.Font.Style);
                }
            }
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

        private void K_4_Click(object sender, EventArgs e)
        {

        }
    }
}
