namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.A1_chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.A2_chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.A3_chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.A4_chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.A1_chart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.A2_chart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.A3_chart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.A4_chart)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.A4_chart, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.A3_chart, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.A2_chart, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.A1_chart, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1337, 1033);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // A1_chart
            // 
            this.A1_chart.BackColor = System.Drawing.Color.Black;
            chartArea4.BackColor = System.Drawing.Color.Black;
            chartArea4.InnerPlotPosition.Auto = false;
            chartArea4.InnerPlotPosition.Height = 77.84887F;
            chartArea4.InnerPlotPosition.Width = 93.36444F;
            chartArea4.InnerPlotPosition.Y = 5.5914F;
            chartArea4.Name = "ChartArea1";
            this.A1_chart.ChartAreas.Add(chartArea4);
            this.A1_chart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend4.BackColor = System.Drawing.Color.Black;
            legend4.ForeColor = System.Drawing.Color.White;
            legend4.Name = "Legend1";
            this.A1_chart.Legends.Add(legend4);
            this.A1_chart.Location = new System.Drawing.Point(4, 4);
            this.A1_chart.Name = "A1_chart";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.A1_chart.Series.Add(series4);
            this.A1_chart.Size = new System.Drawing.Size(1329, 251);
            this.A1_chart.TabIndex = 10;
            this.A1_chart.Text = "chart3";
            // 
            // A2_chart
            // 
            this.A2_chart.BackColor = System.Drawing.Color.Black;
            chartArea3.BackColor = System.Drawing.Color.Black;
            chartArea3.InnerPlotPosition.Auto = false;
            chartArea3.InnerPlotPosition.Height = 77.84887F;
            chartArea3.InnerPlotPosition.Width = 93.36444F;
            chartArea3.InnerPlotPosition.Y = 5.5914F;
            chartArea3.Name = "ChartArea1";
            this.A2_chart.ChartAreas.Add(chartArea3);
            this.A2_chart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend3.BackColor = System.Drawing.Color.Black;
            legend3.ForeColor = System.Drawing.Color.White;
            legend3.Name = "Legend1";
            this.A2_chart.Legends.Add(legend3);
            this.A2_chart.Location = new System.Drawing.Point(4, 262);
            this.A2_chart.Name = "A2_chart";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.A2_chart.Series.Add(series3);
            this.A2_chart.Size = new System.Drawing.Size(1329, 251);
            this.A2_chart.TabIndex = 11;
            this.A2_chart.Text = "chart3";
            // 
            // A3_chart
            // 
            this.A3_chart.BackColor = System.Drawing.Color.Black;
            chartArea2.BackColor = System.Drawing.Color.Black;
            chartArea2.InnerPlotPosition.Auto = false;
            chartArea2.InnerPlotPosition.Height = 77.84887F;
            chartArea2.InnerPlotPosition.Width = 93.36444F;
            chartArea2.InnerPlotPosition.Y = 5.5914F;
            chartArea2.Name = "ChartArea1";
            this.A3_chart.ChartAreas.Add(chartArea2);
            this.A3_chart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.BackColor = System.Drawing.Color.Black;
            legend2.ForeColor = System.Drawing.Color.White;
            legend2.Name = "Legend1";
            this.A3_chart.Legends.Add(legend2);
            this.A3_chart.Location = new System.Drawing.Point(4, 520);
            this.A3_chart.Name = "A3_chart";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.A3_chart.Series.Add(series2);
            this.A3_chart.Size = new System.Drawing.Size(1329, 251);
            this.A3_chart.TabIndex = 12;
            this.A3_chart.Text = "chart3";
            // 
            // A4_chart
            // 
            this.A4_chart.BackColor = System.Drawing.Color.Black;
            chartArea1.BackColor = System.Drawing.Color.Black;
            chartArea1.InnerPlotPosition.Auto = false;
            chartArea1.InnerPlotPosition.Height = 77.84887F;
            chartArea1.InnerPlotPosition.Width = 93.36444F;
            chartArea1.InnerPlotPosition.Y = 5.5914F;
            chartArea1.Name = "ChartArea1";
            this.A4_chart.ChartAreas.Add(chartArea1);
            this.A4_chart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.BackColor = System.Drawing.Color.Black;
            legend1.ForeColor = System.Drawing.Color.White;
            legend1.Name = "Legend1";
            this.A4_chart.Legends.Add(legend1);
            this.A4_chart.Location = new System.Drawing.Point(4, 778);
            this.A4_chart.Name = "A4_chart";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.A4_chart.Series.Add(series1);
            this.A4_chart.Size = new System.Drawing.Size(1329, 251);
            this.A4_chart.TabIndex = 13;
            this.A4_chart.Text = "chart3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1337, 1033);
            this.Controls.Add(this.tableLayoutPanel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yoğun Bakım";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.A1_chart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.A2_chart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.A3_chart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.A4_chart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart A4_chart;
        private System.Windows.Forms.DataVisualization.Charting.Chart A3_chart;
        private System.Windows.Forms.DataVisualization.Charting.Chart A2_chart;
        private System.Windows.Forms.DataVisualization.Charting.Chart A1_chart;
    }
}