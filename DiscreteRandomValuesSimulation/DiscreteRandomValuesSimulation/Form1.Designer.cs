namespace DiscreteRandomValuesSimulation
{
    partial class Form_Main
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.splitContainer_Lab9 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel_Main = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel_NumberOfTests = new System.Windows.Forms.TableLayoutPanel();
            this.label_NumberOfTests = new System.Windows.Forms.Label();
            this.textBox_NumberOfTests = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel_Probabilities = new System.Windows.Forms.TableLayoutPanel();
            this.comboBox_Prob5 = new System.Windows.Forms.ComboBox();
            this.comboBox_Prob4 = new System.Windows.Forms.ComboBox();
            this.comboBox_Prob3 = new System.Windows.Forms.ComboBox();
            this.comboBox_Prob2 = new System.Windows.Forms.ComboBox();
            this.label_Prob2 = new System.Windows.Forms.Label();
            this.label_Prob1 = new System.Windows.Forms.Label();
            this.label_Prob3 = new System.Windows.Forms.Label();
            this.label_Prob4 = new System.Windows.Forms.Label();
            this.label_Prob5 = new System.Windows.Forms.Label();
            this.comboBox_Prob1 = new System.Windows.Forms.ComboBox();
            this.button_Start = new System.Windows.Forms.Button();
            this.chart_Statistics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.textBox_Value1 = new System.Windows.Forms.TextBox();
            this.textBox_Value2 = new System.Windows.Forms.TextBox();
            this.textBox_Value3 = new System.Windows.Forms.TextBox();
            this.textBox_Value4 = new System.Windows.Forms.TextBox();
            this.textBox_Value5 = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel_Characteristics = new System.Windows.Forms.TableLayoutPanel();
            this.label_Mean = new System.Windows.Forms.Label();
            this.label_Variance = new System.Windows.Forms.Label();
            this.label_ChiSquared = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer_Lab9)).BeginInit();
            this.splitContainer_Lab9.Panel1.SuspendLayout();
            this.splitContainer_Lab9.Panel2.SuspendLayout();
            this.splitContainer_Lab9.SuspendLayout();
            this.tableLayoutPanel_Main.SuspendLayout();
            this.tableLayoutPanel_NumberOfTests.SuspendLayout();
            this.tableLayoutPanel_Probabilities.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Statistics)).BeginInit();
            this.tableLayoutPanel_Characteristics.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer_Lab9
            // 
            this.splitContainer_Lab9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer_Lab9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer_Lab9.Location = new System.Drawing.Point(0, 0);
            this.splitContainer_Lab9.Name = "splitContainer_Lab9";
            // 
            // splitContainer_Lab9.Panel1
            // 
            this.splitContainer_Lab9.Panel1.Controls.Add(this.tableLayoutPanel_Main);
            // 
            // splitContainer_Lab9.Panel2
            // 
            this.splitContainer_Lab9.Panel2.Controls.Add(this.chart_Statistics);
            this.splitContainer_Lab9.Size = new System.Drawing.Size(1524, 761);
            this.splitContainer_Lab9.SplitterDistance = 363;
            this.splitContainer_Lab9.TabIndex = 1;
            // 
            // tableLayoutPanel_Main
            // 
            this.tableLayoutPanel_Main.ColumnCount = 1;
            this.tableLayoutPanel_Main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Main.Controls.Add(this.tableLayoutPanel_NumberOfTests, 0, 1);
            this.tableLayoutPanel_Main.Controls.Add(this.tableLayoutPanel_Probabilities, 0, 0);
            this.tableLayoutPanel_Main.Controls.Add(this.button_Start, 0, 2);
            this.tableLayoutPanel_Main.Controls.Add(this.tableLayoutPanel_Characteristics, 0, 3);
            this.tableLayoutPanel_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Main.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel_Main.Name = "tableLayoutPanel_Main";
            this.tableLayoutPanel_Main.RowCount = 4;
            this.tableLayoutPanel_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 83.73494F));
            this.tableLayoutPanel_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.26506F));
            this.tableLayoutPanel_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53F));
            this.tableLayoutPanel_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 373F));
            this.tableLayoutPanel_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel_Main.Size = new System.Drawing.Size(361, 759);
            this.tableLayoutPanel_Main.TabIndex = 0;
            // 
            // tableLayoutPanel_NumberOfTests
            // 
            this.tableLayoutPanel_NumberOfTests.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel_NumberOfTests.ColumnCount = 2;
            this.tableLayoutPanel_NumberOfTests.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.5F));
            this.tableLayoutPanel_NumberOfTests.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37.5F));
            this.tableLayoutPanel_NumberOfTests.Controls.Add(this.label_NumberOfTests, 0, 0);
            this.tableLayoutPanel_NumberOfTests.Controls.Add(this.textBox_NumberOfTests, 1, 0);
            this.tableLayoutPanel_NumberOfTests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_NumberOfTests.Location = new System.Drawing.Point(3, 281);
            this.tableLayoutPanel_NumberOfTests.Name = "tableLayoutPanel_NumberOfTests";
            this.tableLayoutPanel_NumberOfTests.RowCount = 1;
            this.tableLayoutPanel_NumberOfTests.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_NumberOfTests.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tableLayoutPanel_NumberOfTests.Size = new System.Drawing.Size(355, 48);
            this.tableLayoutPanel_NumberOfTests.TabIndex = 0;
            // 
            // label_NumberOfTests
            // 
            this.label_NumberOfTests.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_NumberOfTests.AutoSize = true;
            this.label_NumberOfTests.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_NumberOfTests.Location = new System.Drawing.Point(4, 13);
            this.label_NumberOfTests.Name = "label_NumberOfTests";
            this.label_NumberOfTests.Size = new System.Drawing.Size(198, 21);
            this.label_NumberOfTests.TabIndex = 0;
            this.label_NumberOfTests.Text = "Количество испытаний";
            // 
            // textBox_NumberOfTests
            // 
            this.textBox_NumberOfTests.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_NumberOfTests.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_NumberOfTests.Location = new System.Drawing.Point(250, 11);
            this.textBox_NumberOfTests.Name = "textBox_NumberOfTests";
            this.textBox_NumberOfTests.Size = new System.Drawing.Size(76, 26);
            this.textBox_NumberOfTests.TabIndex = 1;
            this.textBox_NumberOfTests.Text = "10";
            // 
            // tableLayoutPanel_Probabilities
            // 
            this.tableLayoutPanel_Probabilities.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel_Probabilities.ColumnCount = 3;
            this.tableLayoutPanel_Probabilities.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel_Probabilities.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel_Probabilities.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel_Probabilities.Controls.Add(this.textBox_Value5, 2, 4);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.textBox_Value4, 2, 3);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.textBox_Value3, 2, 2);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.textBox_Value2, 2, 1);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.comboBox_Prob5, 1, 4);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.comboBox_Prob4, 1, 3);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.comboBox_Prob3, 1, 2);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.comboBox_Prob2, 1, 1);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.label_Prob2, 0, 1);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.label_Prob1, 0, 0);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.label_Prob3, 0, 2);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.label_Prob4, 0, 3);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.label_Prob5, 0, 4);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.comboBox_Prob1, 1, 0);
            this.tableLayoutPanel_Probabilities.Controls.Add(this.textBox_Value1, 2, 0);
            this.tableLayoutPanel_Probabilities.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Probabilities.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel_Probabilities.Name = "tableLayoutPanel_Probabilities";
            this.tableLayoutPanel_Probabilities.RowCount = 5;
            this.tableLayoutPanel_Probabilities.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel_Probabilities.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel_Probabilities.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel_Probabilities.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel_Probabilities.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel_Probabilities.Size = new System.Drawing.Size(355, 272);
            this.tableLayoutPanel_Probabilities.TabIndex = 1;
            // 
            // comboBox_Prob5
            // 
            this.comboBox_Prob5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comboBox_Prob5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox_Prob5.FormattingEnabled = true;
            this.comboBox_Prob5.Items.AddRange(new object[] {
            "auto"});
            this.comboBox_Prob5.Location = new System.Drawing.Point(147, 230);
            this.comboBox_Prob5.Name = "comboBox_Prob5";
            this.comboBox_Prob5.Size = new System.Drawing.Size(60, 27);
            this.comboBox_Prob5.TabIndex = 10;
            this.comboBox_Prob5.Text = "auto";
            // 
            // comboBox_Prob4
            // 
            this.comboBox_Prob4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comboBox_Prob4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox_Prob4.FormattingEnabled = true;
            this.comboBox_Prob4.Items.AddRange(new object[] {
            "auto"});
            this.comboBox_Prob4.Location = new System.Drawing.Point(147, 176);
            this.comboBox_Prob4.Name = "comboBox_Prob4";
            this.comboBox_Prob4.Size = new System.Drawing.Size(60, 27);
            this.comboBox_Prob4.TabIndex = 9;
            this.comboBox_Prob4.Text = "auto";
            // 
            // comboBox_Prob3
            // 
            this.comboBox_Prob3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comboBox_Prob3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox_Prob3.FormattingEnabled = true;
            this.comboBox_Prob3.Items.AddRange(new object[] {
            "auto"});
            this.comboBox_Prob3.Location = new System.Drawing.Point(147, 122);
            this.comboBox_Prob3.Name = "comboBox_Prob3";
            this.comboBox_Prob3.Size = new System.Drawing.Size(60, 27);
            this.comboBox_Prob3.TabIndex = 8;
            this.comboBox_Prob3.Text = "auto";
            // 
            // comboBox_Prob2
            // 
            this.comboBox_Prob2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comboBox_Prob2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox_Prob2.FormattingEnabled = true;
            this.comboBox_Prob2.Items.AddRange(new object[] {
            "auto"});
            this.comboBox_Prob2.Location = new System.Drawing.Point(147, 68);
            this.comboBox_Prob2.Name = "comboBox_Prob2";
            this.comboBox_Prob2.Size = new System.Drawing.Size(60, 27);
            this.comboBox_Prob2.TabIndex = 7;
            this.comboBox_Prob2.Text = "auto";
            // 
            // label_Prob2
            // 
            this.label_Prob2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label_Prob2.AutoSize = true;
            this.label_Prob2.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Prob2.Location = new System.Drawing.Point(44, 68);
            this.label_Prob2.Name = "label_Prob2";
            this.label_Prob2.Size = new System.Drawing.Size(31, 27);
            this.label_Prob2.TabIndex = 2;
            this.label_Prob2.Text = "p₂";
            // 
            // label_Prob1
            // 
            this.label_Prob1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label_Prob1.AutoSize = true;
            this.label_Prob1.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Prob1.Location = new System.Drawing.Point(44, 14);
            this.label_Prob1.Name = "label_Prob1";
            this.label_Prob1.Size = new System.Drawing.Size(31, 27);
            this.label_Prob1.TabIndex = 0;
            this.label_Prob1.Text = "p₁";
            // 
            // label_Prob3
            // 
            this.label_Prob3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label_Prob3.AutoSize = true;
            this.label_Prob3.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Prob3.Location = new System.Drawing.Point(44, 122);
            this.label_Prob3.Name = "label_Prob3";
            this.label_Prob3.Size = new System.Drawing.Size(31, 27);
            this.label_Prob3.TabIndex = 3;
            this.label_Prob3.Text = "p₃";
            // 
            // label_Prob4
            // 
            this.label_Prob4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label_Prob4.AutoSize = true;
            this.label_Prob4.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Prob4.Location = new System.Drawing.Point(44, 176);
            this.label_Prob4.Name = "label_Prob4";
            this.label_Prob4.Size = new System.Drawing.Size(31, 27);
            this.label_Prob4.TabIndex = 4;
            this.label_Prob4.Text = "p₄";
            // 
            // label_Prob5
            // 
            this.label_Prob5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label_Prob5.AutoSize = true;
            this.label_Prob5.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Prob5.Location = new System.Drawing.Point(44, 230);
            this.label_Prob5.Name = "label_Prob5";
            this.label_Prob5.Size = new System.Drawing.Size(31, 27);
            this.label_Prob5.TabIndex = 5;
            this.label_Prob5.Text = "p₅";
            // 
            // comboBox_Prob1
            // 
            this.comboBox_Prob1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comboBox_Prob1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox_Prob1.FormattingEnabled = true;
            this.comboBox_Prob1.Items.AddRange(new object[] {
            "auto"});
            this.comboBox_Prob1.Location = new System.Drawing.Point(147, 14);
            this.comboBox_Prob1.Name = "comboBox_Prob1";
            this.comboBox_Prob1.Size = new System.Drawing.Size(60, 27);
            this.comboBox_Prob1.TabIndex = 6;
            this.comboBox_Prob1.Text = "auto";
            // 
            // button_Start
            // 
            this.button_Start.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button_Start.AutoSize = true;
            this.button_Start.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Start.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_Start.Location = new System.Drawing.Point(143, 341);
            this.button_Start.Name = "button_Start";
            this.button_Start.Size = new System.Drawing.Size(75, 34);
            this.button_Start.TabIndex = 2;
            this.button_Start.Text = "Старт";
            this.button_Start.UseVisualStyleBackColor = true;
            this.button_Start.Click += new System.EventHandler(this.button_Start_Click);
            // 
            // chart_Statistics
            // 
            chartArea2.AxisX.Interval = 1D;
            chartArea2.AxisX.IsLabelAutoFit = false;
            chartArea2.AxisX.LabelStyle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            chartArea2.AxisX.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea2.AxisX.Title = "X";
            chartArea2.AxisX.TitleFont = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            chartArea2.AxisY.Interval = 0.05D;
            chartArea2.AxisY.IsLabelAutoFit = false;
            chartArea2.AxisY.LabelStyle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            chartArea2.AxisY.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea2.AxisY.Minimum = 0D;
            chartArea2.AxisY.Title = "pᵢ";
            chartArea2.AxisY.TitleFont = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            chartArea2.Name = "ChartArea";
            this.chart_Statistics.ChartAreas.Add(chartArea2);
            this.chart_Statistics.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            legend2.IsTextAutoFit = false;
            legend2.Name = "Legend";
            legend2.TitleFont = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chart_Statistics.Legends.Add(legend2);
            this.chart_Statistics.Location = new System.Drawing.Point(0, 0);
            this.chart_Statistics.Name = "chart_Statistics";
            series3.ChartArea = "ChartArea";
            series3.Color = System.Drawing.Color.LightSkyBlue;
            series3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            series3.IsValueShownAsLabel = true;
            series3.LabelFormat = "0.000";
            series3.Legend = "Legend";
            series3.LegendText = "Эмпирическое распределение";
            series3.Name = "Series_Empirical";
            series4.ChartArea = "ChartArea";
            series4.Color = System.Drawing.Color.Coral;
            series4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            series4.IsValueShownAsLabel = true;
            series4.LabelFormat = "0.000";
            series4.Legend = "Legend";
            series4.LegendText = "Теоретическое распределение";
            series4.Name = "Series_Theoretical";
            this.chart_Statistics.Series.Add(series3);
            this.chart_Statistics.Series.Add(series4);
            this.chart_Statistics.Size = new System.Drawing.Size(1155, 759);
            this.chart_Statistics.TabIndex = 0;
            this.chart_Statistics.Text = "chart1";
            // 
            // textBox_Value1
            // 
            this.textBox_Value1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_Value1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_Value1.Location = new System.Drawing.Point(265, 14);
            this.textBox_Value1.Name = "textBox_Value1";
            this.textBox_Value1.Size = new System.Drawing.Size(60, 26);
            this.textBox_Value1.TabIndex = 11;
            this.textBox_Value1.Text = "0";
            // 
            // textBox_Value2
            // 
            this.textBox_Value2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_Value2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_Value2.Location = new System.Drawing.Point(265, 68);
            this.textBox_Value2.Name = "textBox_Value2";
            this.textBox_Value2.Size = new System.Drawing.Size(60, 26);
            this.textBox_Value2.TabIndex = 12;
            this.textBox_Value2.Text = "1";
            // 
            // textBox_Value3
            // 
            this.textBox_Value3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_Value3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_Value3.Location = new System.Drawing.Point(265, 122);
            this.textBox_Value3.Name = "textBox_Value3";
            this.textBox_Value3.Size = new System.Drawing.Size(60, 26);
            this.textBox_Value3.TabIndex = 13;
            this.textBox_Value3.Text = "2";
            // 
            // textBox_Value4
            // 
            this.textBox_Value4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_Value4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_Value4.Location = new System.Drawing.Point(265, 176);
            this.textBox_Value4.Name = "textBox_Value4";
            this.textBox_Value4.Size = new System.Drawing.Size(60, 26);
            this.textBox_Value4.TabIndex = 14;
            this.textBox_Value4.Text = "3";
            // 
            // textBox_Value5
            // 
            this.textBox_Value5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox_Value5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_Value5.Location = new System.Drawing.Point(265, 231);
            this.textBox_Value5.Name = "textBox_Value5";
            this.textBox_Value5.Size = new System.Drawing.Size(60, 26);
            this.textBox_Value5.TabIndex = 15;
            this.textBox_Value5.Text = "4";
            // 
            // tableLayoutPanel_Characteristics
            // 
            this.tableLayoutPanel_Characteristics.ColumnCount = 1;
            this.tableLayoutPanel_Characteristics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_Characteristics.Controls.Add(this.label_ChiSquared, 0, 2);
            this.tableLayoutPanel_Characteristics.Controls.Add(this.label_Variance, 0, 1);
            this.tableLayoutPanel_Characteristics.Controls.Add(this.label_Mean, 0, 0);
            this.tableLayoutPanel_Characteristics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Characteristics.Location = new System.Drawing.Point(3, 388);
            this.tableLayoutPanel_Characteristics.Name = "tableLayoutPanel_Characteristics";
            this.tableLayoutPanel_Characteristics.RowCount = 3;
            this.tableLayoutPanel_Characteristics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel_Characteristics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel_Characteristics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel_Characteristics.Size = new System.Drawing.Size(355, 368);
            this.tableLayoutPanel_Characteristics.TabIndex = 3;
            // 
            // label_Mean
            // 
            this.label_Mean.AutoSize = true;
            this.label_Mean.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Mean.Location = new System.Drawing.Point(3, 0);
            this.label_Mean.Name = "label_Mean";
            this.label_Mean.Size = new System.Drawing.Size(47, 19);
            this.label_Mean.TabIndex = 0;
            this.label_Mean.Text = "Mean:";
            // 
            // label_Variance
            // 
            this.label_Variance.AutoSize = true;
            this.label_Variance.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Variance.Location = new System.Drawing.Point(3, 122);
            this.label_Variance.Name = "label_Variance";
            this.label_Variance.Size = new System.Drawing.Size(64, 19);
            this.label_Variance.TabIndex = 1;
            this.label_Variance.Text = "Variance:";
            // 
            // label_ChiSquared
            // 
            this.label_ChiSquared.AutoSize = true;
            this.label_ChiSquared.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_ChiSquared.Location = new System.Drawing.Point(3, 244);
            this.label_ChiSquared.Name = "label_ChiSquared";
            this.label_ChiSquared.Size = new System.Drawing.Size(87, 19);
            this.label_ChiSquared.TabIndex = 2;
            this.label_ChiSquared.Text = "Chi-squared:";
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1524, 761);
            this.Controls.Add(this.splitContainer_Lab9);
            this.Name = "Form_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DiscreteRandomValuesSimulation";
            this.splitContainer_Lab9.Panel1.ResumeLayout(false);
            this.splitContainer_Lab9.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer_Lab9)).EndInit();
            this.splitContainer_Lab9.ResumeLayout(false);
            this.tableLayoutPanel_Main.ResumeLayout(false);
            this.tableLayoutPanel_Main.PerformLayout();
            this.tableLayoutPanel_NumberOfTests.ResumeLayout(false);
            this.tableLayoutPanel_NumberOfTests.PerformLayout();
            this.tableLayoutPanel_Probabilities.ResumeLayout(false);
            this.tableLayoutPanel_Probabilities.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Statistics)).EndInit();
            this.tableLayoutPanel_Characteristics.ResumeLayout(false);
            this.tableLayoutPanel_Characteristics.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer_Lab9;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_Main;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_NumberOfTests;
        private System.Windows.Forms.Label label_NumberOfTests;
        private System.Windows.Forms.TextBox textBox_NumberOfTests;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_Probabilities;
        private System.Windows.Forms.ComboBox comboBox_Prob5;
        private System.Windows.Forms.ComboBox comboBox_Prob4;
        private System.Windows.Forms.ComboBox comboBox_Prob3;
        private System.Windows.Forms.ComboBox comboBox_Prob2;
        private System.Windows.Forms.Label label_Prob2;
        private System.Windows.Forms.Label label_Prob1;
        private System.Windows.Forms.Label label_Prob3;
        private System.Windows.Forms.Label label_Prob4;
        private System.Windows.Forms.Label label_Prob5;
        private System.Windows.Forms.ComboBox comboBox_Prob1;
        private System.Windows.Forms.Button button_Start;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Statistics;
        private System.Windows.Forms.TextBox textBox_Value1;
        private System.Windows.Forms.TextBox textBox_Value5;
        private System.Windows.Forms.TextBox textBox_Value4;
        private System.Windows.Forms.TextBox textBox_Value3;
        private System.Windows.Forms.TextBox textBox_Value2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_Characteristics;
        private System.Windows.Forms.Label label_ChiSquared;
        private System.Windows.Forms.Label label_Variance;
        private System.Windows.Forms.Label label_Mean;
    }
}

