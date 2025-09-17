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
    public partial class GenelYB2 : Form
    {
        public GenelYB2()
        {
            InitializeComponent();
        }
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

        string G2_1query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G2-1'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string G2_2query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G2-2'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string G2_3query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G2-3'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string G2_4query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G2-4'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string G2_5query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G2-5'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";
        string G2_6query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G2-6'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME";

        private void GenelYB2_Load(object sender, EventArgs e)
        {
            DefSeriesDel(G2_1);
            DefSeriesDel(G2_2);
            DefSeriesDel(G2_3);
            DefSeriesDel(G2_4);
            DefSeriesDel(G2_5);
            DefSeriesDel(G2_6);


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

                    var dt_g2_1 = await DatasAsync(con1, G2_1query);
                    var dt_g2_2 = await DatasAsync(con1, G2_2query);
                    var dt_g2_3 = await DatasAsync(con1, G2_3query);
                    var dt_g2_4 = await DatasAsync(con1, G2_4query);
                    var dt_g2_5 = await DatasAsync(con1, G2_5query);
                    var dt_g2_6 = await DatasAsync(con1, G2_6query);

                    ChartSeries(dt_g2_1, G2_1, Color.Red);
                    ChartSeries(dt_g2_2, G2_2, Color.Green);
                    ChartSeries(dt_g2_3, G2_3, Color.Blue);
                    ChartSeries(dt_g2_4, G2_4, Color.Orange);
                    ChartSeries(dt_g2_5, G2_5, Color.Red);
                    ChartSeries(dt_g2_6, G2_6, Color.Green);
                    
                    Titles(dt_g2_1, G2_1);
                    Titles(dt_g2_2, G2_2);
                    Titles(dt_g2_3, G2_3);
                    Titles(dt_g2_4, G2_4);
                    Titles(dt_g2_5, G2_5);
                    Titles(dt_g2_6, G2_6);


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

        private void G2_1_Click(object sender, EventArgs e)
        {

        }
    }
}
