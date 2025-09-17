using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace WindowsFormsApp1
{
    public partial class GenelYB1 : Form
    {
        public System.Windows.Forms.Timer timer1;

        private Dictionary<string, Color> degerColorMapping = new Dictionary<string, Color>()
        {
            { "SPO2", Color.Blue },
            { "HR", Color.Red },
            { "RR", Color.Green },
            { "NBIPMIN", Color.Gray },
            { "NBIPDIA", Color.LightBlue },
            { "NBIPSYS", Color.LightCyan },
        };
        public GenelYB1()
        {
            InitializeComponent();
        }
        string connectStr = "User Id=AYTAM;Password=16@H8t;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=10.35.128.10)(PORT=1521))(CONNECT_DATA=(SID=tiredb)));";

        string G1_1query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-1'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_2query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-2'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_3query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-3'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_4query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-4'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_5query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-5'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_6query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-6'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_7query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-7'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_8query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-8'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_9query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-9'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_10query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-10'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        string G1_11query = @"SELECT VC.YB_ADI ,V.*  
            FROM VENTI2 V,VENTI_CIHAZ VC
            WHERE V.ODAYATAKNO =VC.YATAK_NO  
            AND V.CIHAZ_TYPE =1
            AND V.ODAYATAKNO ='G1-11'
            AND V.TRANS_DATE_TIME BETWEEN  sysdate - interval '120' MINUTE and sysdate
            ORDER BY V.DEGER, V.TRANS_DATE_TIME
            ";
        private async void GenelYB1_Load(object sender, EventArgs e)
        {
            
            DefSeriesDel(G1_1);
            DefSeriesDel(G1_2);
            DefSeriesDel(G1_3);
            DefSeriesDel(G1_4);
            DefSeriesDel(G1_5);
            DefSeriesDel(G1_6);
            DefSeriesDel(G1_7);
            DefSeriesDel(G1_8);
            DefSeriesDel(G1_9);
            DefSeriesDel(G1_10);
            DefSeriesDel(G1_11);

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

                    var dt_g1_1 = await DatasAsync(con1, G1_1query);
                    var dt_g1_2= await DatasAsync(con1, G1_2query);
                    var dt_g1_3 = await DatasAsync(con1, G1_3query);
                    var dt_g1_4 = await DatasAsync(con1, G1_4query);
                    var dt_g1_5 = await DatasAsync(con1, G1_5query);
                    var dt_g1_6 = await DatasAsync(con1, G1_6query);
                    var dt_g1_7 = await DatasAsync(con1, G1_7query);
                    var dt_g1_8 = await DatasAsync(con1, G1_8query);
                    var dt_g1_9 = await DatasAsync(con1, G1_9query);
                    var dt_g1_10 = await DatasAsync(con1, G1_10query);
                    var dt_g1_11 = await DatasAsync(con1, G1_11query);


                    ChartSeries(dt_g1_1, G1_1, Color.Red);
                    ChartSeries(dt_g1_2, G1_2, Color.Green);
                    ChartSeries(dt_g1_3, G1_3, Color.Blue);
                    ChartSeries(dt_g1_4, G1_4, Color.Orange);
                    ChartSeries(dt_g1_5, G1_5, Color.Red);
                    ChartSeries(dt_g1_6, G1_6, Color.Green);
                    ChartSeries(dt_g1_7, G1_7, Color.Blue);
                    ChartSeries(dt_g1_8, G1_8, Color.Orange);
                    ChartSeries(dt_g1_9, G1_9, Color.Red);
                    ChartSeries(dt_g1_10, G1_10, Color.Green);
                    ChartSeries(dt_g1_11, G1_11, Color.Blue);
                    Titles(dt_g1_1, G1_1);
                    Titles(dt_g1_2, G1_2);
                    Titles(dt_g1_3, G1_3);
                    Titles(dt_g1_4, G1_4);
                    Titles(dt_g1_5, G1_5);
                    Titles(dt_g1_6, G1_6);
                    Titles(dt_g1_7, G1_7);
                    Titles(dt_g1_8, G1_8);
                    Titles(dt_g1_9, G1_9);
                    Titles(dt_g1_10, G1_10);
                    Titles(dt_g1_11, G1_11);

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

        private void G1_1_Click(object sender, EventArgs e)
        {

        }
    }
}
