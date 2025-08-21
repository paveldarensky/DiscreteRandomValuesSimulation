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

namespace DiscreteRandomValuesSimulation
{
    public partial class Form_Main : Form
    {
        public Form_Main()
        {
            InitializeComponent();
        }

        private void button_Start_Click(object sender, EventArgs e)
        {
            if (!Validation(out double[] probabilities, out double[] values, out int N))
                return;

            int m = probabilities.Length;
            int[] statistics = new int[m];
            Random rnd = new Random();

            for (int i = 0; i < N; i++)
            {
                double alpha = rnd.NextDouble();
                double a = alpha;
                int k = 0;

                while (a >= probabilities[k])
                {
                    a -= probabilities[k];
                    k++;
                }

                statistics[k]++;
            }

            double[] frequencies = statistics.Select(s => (double)s / N).ToArray();

            DrawChart(probabilities, frequencies, values);
            CalculateAndShowProbCharacteristics(probabilities, frequencies, values, N);
        }

        private void CalculateAndShowProbCharacteristics(double[] theoretical, double[] empirical, double[] values, int N)
        {
            double mean_theoretical = 0, mean_empirical = 0;
            double var_theoretical = 0, var_empirical = 0;
            double chi_squared = 0;

            for (int i = 0; i < theoretical.Length; i++)
            {
                mean_theoretical += theoretical[i] * values[i];
                mean_empirical += empirical[i] * values[i];

                // chi-squared
                if (theoretical[i] > 0)
                {
                    chi_squared += ((empirical[i] - theoretical[i]) * (empirical[i] - theoretical[i])) / theoretical[i];
                }
            }
            chi_squared *= N;

            for (int i = 0; i < theoretical.Length; i++)
            {
                var_theoretical += theoretical[i] * (values[i] - mean_theoretical) * (values[i] - mean_theoretical);
                var_empirical += empirical[i] * (values[i] - mean_empirical) * (values[i] - mean_empirical);
            }

            double abs_mean_error = Math.Abs(mean_empirical - mean_theoretical);
            double abs_var_error = Math.Abs(var_empirical - var_theoretical);

            double relative_mean_error = abs_mean_error / Math.Abs(mean_theoretical);
            double relative_var_error = abs_var_error / Math.Abs(var_theoretical);

            label_Mean.Text = $"Мат. ожидание:\n" +
                              $"  Теоретическое: {mean_theoretical:F3}\n" +
                              $"  Эмпирическое:   {mean_empirical:F3}\n" +
                              $"  Абс. ошибка:     {abs_mean_error:F3}\n" +
                              $"  Отн. ошибка:     {relative_mean_error:P2}";

            label_Variance.Text = $"Дисперсия:\n" +
                                  $"  Теоретическая: {var_theoretical:F3}\n" +
                                  $"  Эмпирическая:  {var_empirical:F3}\n" +
                                  $"  Абс. ошибка:    {abs_var_error:F3}\n" +
                                  $"  Отн. ошибка:     {relative_var_error:P2}";

            double table_chi_squared = 9.488; // для m = 5, alpha = 0.05
            bool hypothesisRejected = chi_squared > table_chi_squared;

            label_ChiSquared.Text = $"Критерий χ²:\n" +
                                    $"  χ² расчётное: {chi_squared:F3}\n" +
                                    $"  χ² табличное: {table_chi_squared:F3}\n" +
                                    $"  Гипотеза {(hypothesisRejected ? "отклоняется" : "принимается")} (при α = 0.05)";
        }

        private bool Validation(out double[] probabilities, out double[] values, out int numTests)
        {
            probabilities = new double[5];
            values = new double[5];
            numTests = 0;

            // Массив TextBox’ов
            TextBox[] textBoxes = new TextBox[]
            {
        textBox_Value1,
        textBox_Value2,
        textBox_Value3,
        textBox_Value4,
        textBox_Value5
            };

            // Сначала обрабатываем все значения
            for (int i = 0; i < textBoxes.Length; i++)
            {
                string text = textBoxes[i].Text;

                if (double.TryParse(text.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                         System.Globalization.CultureInfo.InvariantCulture, out double value))
                {
                    values[i] = value;
                }
                else
                {
                    MessageBox.Show($"Некорректное значение в поле Value{i + 1}.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            // Массив ComboBox’ов
            ComboBox[] comboBoxes = new ComboBox[]
            {
        comboBox_Prob1,
        comboBox_Prob2,
        comboBox_Prob3,
        comboBox_Prob4,
        comboBox_Prob5
            };

            int autoCount = 0;
            double manualSum = 0;

            // Сначала обрабатываем все значения
            for (int i = 0; i < comboBoxes.Length; i++)
            {
                string text = comboBoxes[i].Text.Trim().ToLower();

                if (text == "auto")
                {
                    autoCount++;
                }
                else if (double.TryParse(text.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                         System.Globalization.CultureInfo.InvariantCulture, out double value)
                         && value >= 0 && value <= 1)
                {
                    probabilities[i] = value;
                    manualSum += value;
                }
                else
                {
                    MessageBox.Show($"Некорректное значение в поле A{i + 1}.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            if (manualSum > 1)
            {
                MessageBox.Show("Сумма заданных вероятностей превышает 1.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (autoCount > 0)
            {
                double autoValue = (1.0 - manualSum) / autoCount;
                if (autoValue < 0)
                {
                    MessageBox.Show("Недостаточно вероятности для распределения между 'auto' полями.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                for (int i = 0; i < probabilities.Length; i++)
                {
                    if (comboBoxes[i].Text.Trim().ToLower() == "auto")
                        probabilities[i] = autoValue;
                }
            }
            else
            {
                if (Math.Abs(manualSum - 1.0) > 0.001)
                {
                    MessageBox.Show("Сумма вероятностей должна быть равна 1.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            if (!int.TryParse(textBox_NumberOfTests.Text, out numTests) || numTests <= 0)
            {
                MessageBox.Show("Введите корректное число испытаний.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void DrawChart(double[] theoretical, double[] empirical, double[] values)
        {
            chart_Statistics.Series[0].Points.Clear();
            chart_Statistics.Series[1].Points.Clear();

            chart_Statistics.ChartAreas[0].AxisX.CustomLabels.Clear();

            for (int i = 0; i < theoretical.Length; i++)
            {
                chart_Statistics.Series[1].Points.AddXY(i, theoretical[i]);
                chart_Statistics.Series[0].Points.AddXY(i, empirical[i]);

                CustomLabel label = new CustomLabel();
                label.FromPosition = i - 0.5;
                label.ToPosition = i + 0.5;
                label.Text = values[i].ToString();
                chart_Statistics.ChartAreas[0].AxisX.CustomLabels.Add(label);
            }

            chart_Statistics.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
        }
    }
}
