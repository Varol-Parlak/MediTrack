using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Start : Form
    {
        public Start()
        {
            InitializeComponent();
        }

        string connectStr = "User Id=AYTAM;Password=16@H8t;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=10.35.128.10)(PORT=1521))(CONNECT_DATA=(SID=tiredb)));";

        string get_ybnames = "SELECT DISTINCT YB_ADI FROM VENTI_CIHAZ vc GROUP BY YB_ADI";

        private void Start_Load(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connectStr))
            {
                try
                {
                    con.Open();
                    OracleCommand oracleCommand = new OracleCommand(get_ybnames,con);
                    OracleDataReader reader = oracleCommand.ExecuteReader();
                    comboBox1.Items.Clear();


                    while (reader.Read())
                    {
                        comboBox1.Items.Add(reader.GetString(0));
                    }

                    comboBox1.Text = "Bir Oda Seçin";

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (comboBox1.SelectedItem.ToString() == "Genel YB 1")
            {
                GenelYB1 gyb1 = new GenelYB1();
                gyb1.ShowDialog();
            }
            else if (comboBox1.SelectedItem.ToString() == "Acil YB")
            {
                Form1 f = new Form1();
                f.ShowDialog();
            }
            else if (comboBox1.SelectedItem.ToString() == "Genel YB 2")
            {
                GenelYB2 gyb2 = new GenelYB2();
                gyb2.ShowDialog();
            }
            else if (comboBox1.SelectedItem.ToString() == "Genel YB 3")
            {
                GenelYB3 gyb3 = new GenelYB3();
                gyb3.ShowDialog();
            }
            else if (comboBox1.SelectedItem.ToString() == "Koroner Kardiyoloji YB")
            {
                KKYB kKYB = new KKYB();
                kKYB.ShowDialog();
            }
            else
            {
                MessageBox.Show("Bir Değer Seçmek Zorunludur");
            }
        }
    }
}
