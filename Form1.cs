using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Chart chart;
        private DataSet dataSet;
        public Form1()
        {
            InitializeComponent();
            DataTable table = new DataTable("Results");
            dataSet = new DataSet("CalculationData");
            dataSet.Tables.Add(table);

            table.Columns.Add("i", typeof(int));
            table.Columns.Add("j", typeof(int));
            table.Columns.Add("x", typeof(double));
            table.Columns.Add("a", typeof(double));
            table.Columns.Add("z", typeof(double));
            table.Columns.Add("y", typeof(double));

            double[] xValues = { 1.1, 1.4, 1.8, 2.2, 2.5, 3.1 };
            double[] aValues = { 0.2, 0.5, 0.9 };

            for (int i = 0; i < xValues.Length; i++)
            {
                double x = xValues[i];
                double z = Math.Log10(3.8 * x);

                for (int j = 0; j < aValues.Length; j++)
                {
                    double a = aValues[j];

                    double y = 0.88 * z +
           (a - Math.Pow(z, 2) +
           Math.Pow(a, 2.5) -
           Math.Pow(z, 0.45));

                    table.Rows.Add(
                        i + 1,
                        j + 1,
                        x,
                        a,
                        z,
                        y
                    );
                }
            }

            dataGridViewResults.DataSource = dataSet;
            dataGridViewResults.DataMember = "Results";

            chart = new Chart();

            chart.Name = "chartResults";
            chart.Location = new Point(20, 320);
            chart.Size = new Size(760, 250);

            ChartArea area = new ChartArea();
            chart.ChartAreas.Add(area);

            foreach (double aValue in aValues)
            {
                Series series = new Series("a = " + aValue);
                series.ChartType = SeriesChartType.Line;
                series.BorderWidth = 2;

                foreach (DataRow row in table.Rows)
                {
                    double a = Convert.ToDouble(row["a"]);

                    if (a == aValue)
                    {
                        double x = Convert.ToDouble(row["x"]);
                        double y = Convert.ToDouble(row["y"]);

                        series.Points.AddXY(x, y);
                    }
                }

                chart.Series.Add(series);
            }

            this.Controls.Add(chart);
        }

        private void toolStripButtonSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "XML files (*.xml)|*.xml";
                dialog.Title = "Зберегти таблицю";
                dialog.FileName = "Results.xml";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    dataSet.WriteXml(dialog.FileName, XmlWriteMode.WriteSchema);
                    MessageBox.Show("Таблицю збережено!");
                }
            }
        }

        private void toolStripButtonOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "XML files (*.xml)|*.xml";
                dialog.Title = "Відкрити таблицю";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    dataSet.Clear();
                    dataSet.ReadXml(dialog.FileName);

                    MessageBox.Show("Таблицю відкрито!");
                }
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            if (dataGridViewResults.CurrentRow == null ||
                dataGridViewResults.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Виберіть рядок таблиці!");
                return;
            }

            DataGridViewRow row = dataGridViewResults.CurrentRow;

            double x = Convert.ToDouble(row.Cells["x"].Value);
            double a = Convert.ToDouble(row.Cells["a"].Value);

            double z = Math.Log10(3.8 * x);

            double y = 0.88 * z +
                       (a - Math.Pow(z, 2) +
                       Math.Pow(a, 2.5) -
                       Math.Pow(z, 0.45));

            row.Cells["z"].Value = z;
            row.Cells["y"].Value = y;

            MessageBox.Show("Обчислення виконано!");
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridViewResults.Rows)
            {
                if (row.IsNewRow)
                    continue;

                double x = Convert.ToDouble(row.Cells["x"].Value);
                double a = Convert.ToDouble(row.Cells["a"].Value);

                double z = Math.Log10(3.8 * x);

                double y = 0.88 * z +
                           (a - Math.Pow(z, 2) +
                           Math.Pow(a, 2.5) -
                           Math.Pow(z, 0.45));

                row.Cells["z"].Value = z;
                row.Cells["y"].Value = y;
            }

            MessageBox.Show("Усі рядки таблиці перераховано!");
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            chart.Series.Clear();

            double[] aValues = { 0.2, 0.5, 0.9 };

            foreach (double aValue in aValues)
            {
                Series series = new Series("a = " + aValue);
                series.ChartType = SeriesChartType.Line;
                series.BorderWidth = 2;
                series.XValueType = ChartValueType.Double;
                series.YValueType = ChartValueType.Double;

                foreach (DataRow row in dataSet.Tables["Results"].Rows)
                {
                    double a = Convert.ToDouble(row["a"]);

                    if (Math.Abs(a - aValue) < 0.000001)
                    {
                        double x = Convert.ToDouble(row["x"]);
                        double y = Convert.ToDouble(row["y"]);

                        series.Points.AddXY(x, y);
                    }
                }

                chart.Series.Add(series);
            }

            MessageBox.Show("Графік побудовано!");
        }
    }
}
