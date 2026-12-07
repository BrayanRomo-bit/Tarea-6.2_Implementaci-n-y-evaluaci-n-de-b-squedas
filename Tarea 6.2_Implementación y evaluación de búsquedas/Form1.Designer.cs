using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tarea_6._2_Implementación_y_evaluación_de_búsquedas
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyleSingle = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyleSingle = new DataGridViewCellStyle();
            DataGridViewCellStyle numStyleSingle = new DataGridViewCellStyle();
            DataGridViewCellStyle headerStyleBench = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyleBench = new DataGridViewCellStyle();
            DataGridViewCellStyle numStyleBench = new DataGridViewCellStyle();

            tlpRoot = new TableLayoutPanel();
            pnlTop = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblSize = new Label();
            nudSize = new NumericUpDown();
            btnGenerate = new Button();
            lblDatasetSummary = new Label();
            tabControlMain = new TabControl();
            tabSingle = new TabPage();
            tlpSingle = new TableLayoutPanel();
            pnlSearchBar = new Panel();
            lblTargetKey = new Label();
            txtTargetKey = new TextBox();
            btnSearch = new Button();
            btnPickHit = new Button();
            btnPickMiss = new Button();
            dgvSingle = new DataGridView();
            colSingleAlgoritmo = new DataGridViewTextBoxColumn();
            colSingleEstado = new DataGridViewTextBoxColumn();
            colSinglePosicion = new DataGridViewTextBoxColumn();
            colSingleComparaciones = new DataGridViewTextBoxColumn();
            colSingleIteraciones = new DataGridViewTextBoxColumn();
            colSingleTiempo = new DataGridViewTextBoxColumn();
            picSingleChart = new PictureBox();
            tabMulti = new TabPage();
            tlpMulti = new TableLayoutPanel();
            pnlMultiTop = new Panel();
            btnRunBenchmark = new Button();
            lblScenario = new Label();
            cmbScenarioFilter = new ComboBox();
            btnExportCsv = new Button();
            lblBenchmarkStatus = new Label();
            dgvBenchmark = new DataGridView();
            colBenchN = new DataGridViewTextBoxColumn();
            colBenchEscenario = new DataGridViewTextBoxColumn();
            colBenchAlgoritmo = new DataGridViewTextBoxColumn();
            colBenchCompAvg = new DataGridViewTextBoxColumn();
            colBenchIterAvg = new DataGridViewTextBoxColumn();
            colBenchTiempoUs = new DataGridViewTextBoxColumn();
            picCharts = new PictureBox();

            tlpRoot.SuspendLayout();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).BeginInit();
            tabControlMain.SuspendLayout();
            tabSingle.SuspendLayout();
            tlpSingle.SuspendLayout();
            pnlSearchBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSingle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSingleChart).BeginInit();
            tabMulti.SuspendLayout();
            tlpMulti.SuspendLayout();
            pnlMultiTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmark).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCharts).BeginInit();
            SuspendLayout();

            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlTop, 0, 0);
            tlpRoot.Controls.Add(tabControlMain, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(18, 16, 18, 16);
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1060, 680);
            tlpRoot.TabIndex = 0;

            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblSubtitle);
            pnlTop.Controls.Add(lblSize);
            pnlTop.Controls.Add(nudSize);
            pnlTop.Controls.Add(btnGenerate);
            pnlTop.Controls.Add(lblDatasetSummary);
            pnlTop.Dock = DockStyle.Fill;
            pnlTop.Location = new Point(21, 19);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1018, 80);
            pnlTop.TabIndex = 0;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 12.5F);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(16, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(315, 23);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Evaluación Empírica de Búsquedas";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.75F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(342, 15);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(274, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Secuencial O(N) · Binaria O(log N) · Tabla Hash O(1)";

            lblSize.AutoSize = true;
            lblSize.Font = new Font("Segoe UI Semibold", 9.25F);
            lblSize.ForeColor = Color.FromArgb(51, 65, 85);
            lblSize.Location = new Point(16, 46);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(66, 16);
            lblSize.TabIndex = 2;
            lblSize.Text = "N (datos):";

            nudSize.Font = new Font("Segoe UI", 9.5F);
            nudSize.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSize.Location = new Point(90, 43);
            nudSize.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
            nudSize.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudSize.Name = "nudSize";
            nudSize.Size = new Size(100, 24);
            nudSize.TabIndex = 3;
            nudSize.ThousandsSeparator = true;
            nudSize.Value = new decimal(new int[] { 10000, 0, 0, 0 });

            btnGenerate.BackColor = Color.FromArgb(37, 99, 235);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI Semibold", 9.25F);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(202, 40);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(136, 30);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Generar Datos";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;

            lblDatasetSummary.AutoSize = true;
            lblDatasetSummary.Font = new Font("Segoe UI", 9F);
            lblDatasetSummary.ForeColor = Color.FromArgb(71, 85, 105);
            lblDatasetSummary.Location = new Point(356, 47);
            lblDatasetSummary.Name = "lblDatasetSummary";
            lblDatasetSummary.Size = new Size(44, 15);
            lblDatasetSummary.TabIndex = 5;
            lblDatasetSummary.Text = "Listo.";

            tabControlMain.Controls.Add(tabSingle);
            tabControlMain.Controls.Add(tabMulti);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Font = new Font("Segoe UI Semibold", 9.5F);
            tabControlMain.Location = new Point(21, 108);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.Padding = new Point(16, 7);
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1018, 553);
            tabControlMain.TabIndex = 1;

            tabSingle.BackColor = Color.FromArgb(244, 246, 250);
            tabSingle.Controls.Add(tlpSingle);
            tabSingle.Font = new Font("Segoe UI", 9.5F);
            tabSingle.Location = new Point(4, 30);
            tabSingle.Name = "tabSingle";
            tabSingle.Padding = new Padding(12);
            tabSingle.Size = new Size(1010, 519);
            tabSingle.TabIndex = 0;
            tabSingle.Text = "Búsqueda Individual";

            tlpSingle.ColumnCount = 1;
            tlpSingle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSingle.Controls.Add(pnlSearchBar, 0, 0);
            tlpSingle.Controls.Add(dgvSingle, 0, 1);
            tlpSingle.Controls.Add(picSingleChart, 0, 2);
            tlpSingle.Dock = DockStyle.Fill;
            tlpSingle.Location = new Point(12, 12);
            tlpSingle.Name = "tlpSingle";
            tlpSingle.RowCount = 3;
            tlpSingle.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpSingle.RowStyles.Add(new RowStyle(SizeType.Absolute, 168F));
            tlpSingle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSingle.Size = new Size(986, 495);
            tlpSingle.TabIndex = 0;

            pnlSearchBar.BackColor = Color.White;
            pnlSearchBar.Controls.Add(lblTargetKey);
            pnlSearchBar.Controls.Add(txtTargetKey);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(btnPickHit);
            pnlSearchBar.Controls.Add(btnPickMiss);
            pnlSearchBar.Dock = DockStyle.Fill;
            pnlSearchBar.Location = new Point(0, 0);
            pnlSearchBar.Margin = new Padding(0, 0, 0, 10);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(986, 48);
            pnlSearchBar.TabIndex = 0;

            lblTargetKey.AutoSize = true;
            lblTargetKey.Font = new Font("Segoe UI Semibold", 9.25F);
            lblTargetKey.ForeColor = Color.FromArgb(51, 65, 85);
            lblTargetKey.Location = new Point(16, 15);
            lblTargetKey.Name = "lblTargetKey";
            lblTargetKey.Size = new Size(97, 16);
            lblTargetKey.TabIndex = 0;
            lblTargetKey.Text = "Clave a buscar:";

            txtTargetKey.Font = new Font("Segoe UI", 10F);
            txtTargetKey.Location = new Point(120, 11);
            txtTargetKey.Name = "txtTargetKey";
            txtTargetKey.Size = new Size(148, 25);
            txtTargetKey.TabIndex = 1;
            txtTargetKey.KeyDown += txtTargetKey_KeyDown;

            btnSearch.BackColor = Color.FromArgb(5, 150, 105);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 9.25F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(282, 9);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 30);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Buscar";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            btnPickHit.BackColor = Color.FromArgb(239, 246, 255);
            btnPickHit.Cursor = Cursors.Hand;
            btnPickHit.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
            btnPickHit.FlatStyle = FlatStyle.Flat;
            btnPickHit.Font = new Font("Segoe UI Semibold", 9F);
            btnPickHit.ForeColor = Color.FromArgb(29, 78, 216);
            btnPickHit.Location = new Point(408, 9);
            btnPickHit.Name = "btnPickHit";
            btnPickHit.Size = new Size(136, 30);
            btnPickHit.TabIndex = 3;
            btnPickHit.Text = "Clave Existente";
            btnPickHit.UseVisualStyleBackColor = false;
            btnPickHit.Click += btnPickHit_Click;

            btnPickMiss.BackColor = Color.FromArgb(254, 242, 242);
            btnPickMiss.Cursor = Cursors.Hand;
            btnPickMiss.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnPickMiss.FlatStyle = FlatStyle.Flat;
            btnPickMiss.Font = new Font("Segoe UI Semibold", 9F);
            btnPickMiss.ForeColor = Color.FromArgb(185, 28, 28);
            btnPickMiss.Location = new Point(556, 9);
            btnPickMiss.Name = "btnPickMiss";
            btnPickMiss.Size = new Size(142, 30);
            btnPickMiss.TabIndex = 4;
            btnPickMiss.Text = "Clave Inexistente";
            btnPickMiss.UseVisualStyleBackColor = false;
            btnPickMiss.Click += btnPickMiss_Click;

            dgvSingle.AllowUserToAddRows = false;
            dgvSingle.AllowUserToDeleteRows = false;
            altStyleSingle.BackColor = Color.FromArgb(248, 250, 252);
            dgvSingle.AlternatingRowsDefaultCellStyle = altStyleSingle;
            dgvSingle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSingle.BackgroundColor = Color.White;
            dgvSingle.BorderStyle = BorderStyle.None;
            dgvSingle.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyleSingle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleSingle.BackColor = Color.FromArgb(30, 41, 59);
            headerStyleSingle.Font = new Font("Segoe UI Semibold", 9.25F);
            headerStyleSingle.ForeColor = Color.White;
            headerStyleSingle.Padding = new Padding(8, 0, 8, 0);
            dgvSingle.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSingle.ColumnHeadersDefaultCellStyle = headerStyleSingle;
            dgvSingle.ColumnHeadersHeight = 38;
            dgvSingle.Columns.AddRange(new DataGridViewColumn[]
            {
                colSingleAlgoritmo,
                colSingleEstado,
                colSinglePosicion,
                colSingleComparaciones,
                colSingleIteraciones,
                colSingleTiempo
            });
            dgvSingle.Dock = DockStyle.Fill;
            dgvSingle.EnableHeadersVisualStyles = false;
            dgvSingle.GridColor = Color.FromArgb(226, 232, 240);
            dgvSingle.Location = new Point(0, 58);
            dgvSingle.Margin = new Padding(0, 0, 0, 10);
            dgvSingle.Name = "dgvSingle";
            dgvSingle.ReadOnly = true;
            dgvSingle.RowHeadersVisible = false;
            dgvSingle.RowTemplate.Height = 38;
            dgvSingle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSingle.Size = new Size(986, 158);
            dgvSingle.TabIndex = 1;

            numStyleSingle.Alignment = DataGridViewContentAlignment.MiddleRight;
            numStyleSingle.Padding = new Padding(0, 0, 10, 0);

            colSingleAlgoritmo.FillWeight = 135F;
            colSingleAlgoritmo.HeaderText = "Algoritmo";
            colSingleAlgoritmo.Name = "Algoritmo";
            colSingleAlgoritmo.ReadOnly = true;

            colSingleEstado.FillWeight = 95F;
            colSingleEstado.HeaderText = "Resultado";
            colSingleEstado.Name = "Estado";
            colSingleEstado.ReadOnly = true;

            colSinglePosicion.FillWeight = 125F;
            colSinglePosicion.HeaderText = "Posición / Cubeta";
            colSinglePosicion.Name = "Posicion";
            colSinglePosicion.ReadOnly = true;

            colSingleComparaciones.DefaultCellStyle = numStyleSingle;
            colSingleComparaciones.FillWeight = 90F;
            colSingleComparaciones.HeaderText = "Comparaciones";
            colSingleComparaciones.Name = "Comparaciones";
            colSingleComparaciones.ReadOnly = true;

            colSingleIteraciones.DefaultCellStyle = numStyleSingle;
            colSingleIteraciones.FillWeight = 85F;
            colSingleIteraciones.HeaderText = "Iteraciones";
            colSingleIteraciones.Name = "Iteraciones";
            colSingleIteraciones.ReadOnly = true;

            colSingleTiempo.DefaultCellStyle = numStyleSingle;
            colSingleTiempo.FillWeight = 85F;
            colSingleTiempo.HeaderText = "Tiempo (µs)";
            colSingleTiempo.Name = "TiempoUs";
            colSingleTiempo.ReadOnly = true;

            picSingleChart.BackColor = Color.White;
            picSingleChart.Dock = DockStyle.Fill;
            picSingleChart.Location = new Point(0, 226);
            picSingleChart.Margin = new Padding(0);
            picSingleChart.Name = "picSingleChart";
            picSingleChart.Size = new Size(986, 269);
            picSingleChart.TabIndex = 2;
            picSingleChart.TabStop = false;
            picSingleChart.Paint += picSingleChart_Paint;
            picSingleChart.Resize += picSingleChart_Resize;

            tabMulti.BackColor = Color.FromArgb(244, 246, 250);
            tabMulti.Controls.Add(tlpMulti);
            tabMulti.Font = new Font("Segoe UI", 9.5F);
            tabMulti.Location = new Point(4, 30);
            tabMulti.Name = "tabMulti";
            tabMulti.Padding = new Padding(12);
            tabMulti.Size = new Size(1010, 519);
            tabMulti.TabIndex = 1;
            tabMulti.Text = "Evaluación Empírica (Multi-N)";

            tlpMulti.ColumnCount = 1;
            tlpMulti.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMulti.Controls.Add(pnlMultiTop, 0, 0);
            tlpMulti.Controls.Add(dgvBenchmark, 0, 1);
            tlpMulti.Controls.Add(picCharts, 0, 2);
            tlpMulti.Dock = DockStyle.Fill;
            tlpMulti.Location = new Point(12, 12);
            tlpMulti.Name = "tlpMulti";
            tlpMulti.RowCount = 3;
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            tlpMulti.Size = new Size(986, 495);
            tlpMulti.TabIndex = 0;

            pnlMultiTop.BackColor = Color.White;
            pnlMultiTop.Controls.Add(btnRunBenchmark);
            pnlMultiTop.Controls.Add(lblScenario);
            pnlMultiTop.Controls.Add(cmbScenarioFilter);
            pnlMultiTop.Controls.Add(btnExportCsv);
            pnlMultiTop.Controls.Add(lblBenchmarkStatus);
            pnlMultiTop.Dock = DockStyle.Fill;
            pnlMultiTop.Location = new Point(0, 0);
            pnlMultiTop.Margin = new Padding(0, 0, 0, 10);
            pnlMultiTop.Name = "pnlMultiTop";
            pnlMultiTop.Size = new Size(986, 48);
            pnlMultiTop.TabIndex = 0;

            btnRunBenchmark.BackColor = Color.FromArgb(37, 99, 235);
            btnRunBenchmark.Cursor = Cursors.Hand;
            btnRunBenchmark.FlatAppearance.BorderSize = 0;
            btnRunBenchmark.FlatStyle = FlatStyle.Flat;
            btnRunBenchmark.Font = new Font("Segoe UI Semibold", 9.25F);
            btnRunBenchmark.ForeColor = Color.White;
            btnRunBenchmark.Location = new Point(14, 9);
            btnRunBenchmark.Name = "btnRunBenchmark";
            btnRunBenchmark.Size = new Size(224, 30);
            btnRunBenchmark.TabIndex = 0;
            btnRunBenchmark.Text = "Ejecutar Experimento (1K–100K)";
            btnRunBenchmark.UseVisualStyleBackColor = false;
            btnRunBenchmark.Click += btnRunBenchmark_Click;

            lblScenario.AutoSize = true;
            lblScenario.Font = new Font("Segoe UI Semibold", 9.25F);
            lblScenario.ForeColor = Color.FromArgb(51, 65, 85);
            lblScenario.Location = new Point(256, 16);
            lblScenario.Name = "lblScenario";
            lblScenario.Size = new Size(68, 16);
            lblScenario.TabIndex = 1;
            lblScenario.Text = "Escenario:";

            cmbScenarioFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbScenarioFilter.Font = new Font("Segoe UI", 9.5F);
            cmbScenarioFilter.FormattingEnabled = true;
            cmbScenarioFilter.Items.AddRange(new object[]
            {
                "Mixtas (50/50)",
                "Exitosas (Hits)",
                "Fallidas (Misses)",
                "Todos"
            });
            cmbScenarioFilter.Location = new Point(332, 12);
            cmbScenarioFilter.Name = "cmbScenarioFilter";
            cmbScenarioFilter.Size = new Size(154, 24);
            cmbScenarioFilter.TabIndex = 2;
            cmbScenarioFilter.SelectedIndexChanged += cmbScenarioFilter_SelectedIndexChanged;

            btnExportCsv.BackColor = Color.FromArgb(241, 245, 249);
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.Enabled = false;
            btnExportCsv.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI Semibold", 9F);
            btnExportCsv.ForeColor = Color.FromArgb(51, 65, 85);
            btnExportCsv.Location = new Point(500, 9);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(118, 30);
            btnExportCsv.TabIndex = 3;
            btnExportCsv.Text = "Exportar CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;

            lblBenchmarkStatus.AutoSize = true;
            lblBenchmarkStatus.Font = new Font("Segoe UI", 9F);
            lblBenchmarkStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblBenchmarkStatus.Location = new Point(636, 16);
            lblBenchmarkStatus.Name = "lblBenchmarkStatus";
            lblBenchmarkStatus.Size = new Size(114, 15);
            lblBenchmarkStatus.TabIndex = 4;
            lblBenchmarkStatus.Text = "Listo para evaluar.";

            dgvBenchmark.AllowUserToAddRows = false;
            dgvBenchmark.AllowUserToDeleteRows = false;
            altStyleBench.BackColor = Color.FromArgb(248, 250, 252);
            dgvBenchmark.AlternatingRowsDefaultCellStyle = altStyleBench;
            dgvBenchmark.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenchmark.BackgroundColor = Color.White;
            dgvBenchmark.BorderStyle = BorderStyle.None;
            dgvBenchmark.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyleBench.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleBench.BackColor = Color.FromArgb(30, 41, 59);
            headerStyleBench.Font = new Font("Segoe UI Semibold", 9F);
            headerStyleBench.ForeColor = Color.White;
            headerStyleBench.Padding = new Padding(8, 0, 8, 0);
            dgvBenchmark.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvBenchmark.ColumnHeadersDefaultCellStyle = headerStyleBench;
            dgvBenchmark.ColumnHeadersHeight = 34;
            dgvBenchmark.Columns.AddRange(new DataGridViewColumn[]
            {
                colBenchN,
                colBenchEscenario,
                colBenchAlgoritmo,
                colBenchCompAvg,
                colBenchIterAvg,
                colBenchTiempoUs
            });
            dgvBenchmark.Dock = DockStyle.Fill;
            dgvBenchmark.EnableHeadersVisualStyles = false;
            dgvBenchmark.GridColor = Color.FromArgb(226, 232, 240);
            dgvBenchmark.Location = new Point(0, 58);
            dgvBenchmark.Margin = new Padding(0, 0, 0, 10);
            dgvBenchmark.Name = "dgvBenchmark";
            dgvBenchmark.ReadOnly = true;
            dgvBenchmark.RowHeadersVisible = false;
            dgvBenchmark.RowTemplate.Height = 29;
            dgvBenchmark.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenchmark.Size = new Size(986, 182);
            dgvBenchmark.TabIndex = 1;

            numStyleBench.Alignment = DataGridViewContentAlignment.MiddleRight;
            numStyleBench.Padding = new Padding(0, 0, 10, 0);

            colBenchN.DefaultCellStyle = numStyleBench;
            colBenchN.FillWeight = 70F;
            colBenchN.HeaderText = "N";
            colBenchN.Name = "N";
            colBenchN.ReadOnly = true;

            colBenchEscenario.FillWeight = 100F;
            colBenchEscenario.HeaderText = "Escenario";
            colBenchEscenario.Name = "Escenario";
            colBenchEscenario.ReadOnly = true;

            colBenchAlgoritmo.FillWeight = 135F;
            colBenchAlgoritmo.HeaderText = "Algoritmo";
            colBenchAlgoritmo.Name = "Algoritmo";
            colBenchAlgoritmo.ReadOnly = true;

            colBenchCompAvg.DefaultCellStyle = numStyleBench;
            colBenchCompAvg.FillWeight = 95F;
            colBenchCompAvg.HeaderText = "Comparaciones Prom.";
            colBenchCompAvg.Name = "CompAvg";
            colBenchCompAvg.ReadOnly = true;

            colBenchIterAvg.DefaultCellStyle = numStyleBench;
            colBenchIterAvg.FillWeight = 90F;
            colBenchIterAvg.HeaderText = "Iteraciones Prom.";
            colBenchIterAvg.Name = "IterAvg";
            colBenchIterAvg.ReadOnly = true;

            colBenchTiempoUs.DefaultCellStyle = numStyleBench;
            colBenchTiempoUs.FillWeight = 85F;
            colBenchTiempoUs.HeaderText = "Tiempo (µs)";
            colBenchTiempoUs.Name = "TiempoUs";
            colBenchTiempoUs.ReadOnly = true;

            picCharts.BackColor = Color.White;
            picCharts.Dock = DockStyle.Fill;
            picCharts.Location = new Point(0, 250);
            picCharts.Margin = new Padding(0);
            picCharts.Name = "picCharts";
            picCharts.Size = new Size(986, 245);
            picCharts.TabIndex = 2;
            picCharts.TabStop = false;
            picCharts.Paint += picCharts_Paint;
            picCharts.Resize += picCharts_Resize;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1060, 680);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(920, 580);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Evaluación Empírica de Búsquedas";

            tlpRoot.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).EndInit();
            tabControlMain.ResumeLayout(false);
            tabSingle.ResumeLayout(false);
            tlpSingle.ResumeLayout(false);
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSingle).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSingleChart).EndInit();
            tabMulti.ResumeLayout(false);
            tlpMulti.ResumeLayout(false);
            pnlMultiTop.ResumeLayout(false);
            pnlMultiTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmark).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCharts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private Panel pnlTop;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSize;
        private NumericUpDown nudSize;
        private Button btnGenerate;
        private Label lblDatasetSummary;
        private TabControl tabControlMain;
        private TabPage tabSingle;
        private TableLayoutPanel tlpSingle;
        private Panel pnlSearchBar;
        private Label lblTargetKey;
        private TextBox txtTargetKey;
        private Button btnSearch;
        private Button btnPickHit;
        private Button btnPickMiss;
        private DataGridView dgvSingle;
        private DataGridViewTextBoxColumn colSingleAlgoritmo;
        private DataGridViewTextBoxColumn colSingleEstado;
        private DataGridViewTextBoxColumn colSinglePosicion;
        private DataGridViewTextBoxColumn colSingleComparaciones;
        private DataGridViewTextBoxColumn colSingleIteraciones;
        private DataGridViewTextBoxColumn colSingleTiempo;
        private PictureBox picSingleChart;
        private TabPage tabMulti;
        private TableLayoutPanel tlpMulti;
        private Panel pnlMultiTop;
        private Button btnRunBenchmark;
        private Label lblScenario;
        private ComboBox cmbScenarioFilter;
        private Button btnExportCsv;
        private Label lblBenchmarkStatus;
        private DataGridView dgvBenchmark;
        private DataGridViewTextBoxColumn colBenchN;
        private DataGridViewTextBoxColumn colBenchEscenario;
        private DataGridViewTextBoxColumn colBenchAlgoritmo;
        private DataGridViewTextBoxColumn colBenchCompAvg;
        private DataGridViewTextBoxColumn colBenchIterAvg;
        private DataGridViewTextBoxColumn colBenchTiempoUs;
        private PictureBox picCharts;
    }
}
