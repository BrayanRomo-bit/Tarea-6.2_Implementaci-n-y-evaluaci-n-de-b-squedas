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
            DataGridViewCellStyle headerStyleBench = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyleBench = new DataGridViewCellStyle();

            tlpRoot = new TableLayoutPanel();
            pnlTop = new Panel();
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
            pnlCharts = new Panel();

            tlpRoot.SuspendLayout();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).BeginInit();
            tabControlMain.SuspendLayout();
            tabSingle.SuspendLayout();
            tlpSingle.SuspendLayout();
            pnlSearchBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSingle).BeginInit();
            tabMulti.SuspendLayout();
            tlpMulti.SuspendLayout();
            pnlMultiTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmark).BeginInit();
            SuspendLayout();

            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlTop, 0, 0);
            tlpRoot.Controls.Add(tabControlMain, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(16);
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(980, 620);
            tlpRoot.TabIndex = 0;

            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblSize);
            pnlTop.Controls.Add(nudSize);
            pnlTop.Controls.Add(btnGenerate);
            pnlTop.Controls.Add(lblDatasetSummary);
            pnlTop.Dock = DockStyle.Fill;
            pnlTop.Location = new Point(19, 19);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(942, 48);
            pnlTop.TabIndex = 0;

            lblSize.AutoSize = true;
            lblSize.ForeColor = Color.FromArgb(51, 65, 85);
            lblSize.Location = new Point(14, 15);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(65, 17);
            lblSize.TabIndex = 0;
            lblSize.Text = "N (datos):";

            nudSize.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSize.Location = new Point(88, 12);
            nudSize.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
            nudSize.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudSize.Name = "nudSize";
            nudSize.Size = new Size(96, 25);
            nudSize.TabIndex = 1;
            nudSize.ThousandsSeparator = true;
            nudSize.Value = new decimal(new int[] { 10000, 0, 0, 0 });

            btnGenerate.BackColor = Color.FromArgb(37, 99, 235);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(198, 9);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(132, 30);
            btnGenerate.TabIndex = 2;
            btnGenerate.Text = "Generar Datos";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;

            lblDatasetSummary.AutoSize = true;
            lblDatasetSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblDatasetSummary.Location = new Point(348, 15);
            lblDatasetSummary.Name = "lblDatasetSummary";
            lblDatasetSummary.Size = new Size(44, 17);
            lblDatasetSummary.TabIndex = 3;
            lblDatasetSummary.Text = "Listo.";

            tabControlMain.Controls.Add(tabSingle);
            tabControlMain.Controls.Add(tabMulti);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(19, 76);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.Padding = new Point(14, 6);
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(942, 525);
            tabControlMain.TabIndex = 1;

            tabSingle.BackColor = Color.FromArgb(248, 250, 252);
            tabSingle.Controls.Add(tlpSingle);
            tabSingle.Location = new Point(4, 30);
            tabSingle.Name = "tabSingle";
            tabSingle.Padding = new Padding(12);
            tabSingle.Size = new Size(934, 491);
            tabSingle.TabIndex = 0;
            tabSingle.Text = "Búsqueda Individual";

            tlpSingle.ColumnCount = 1;
            tlpSingle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSingle.Controls.Add(pnlSearchBar, 0, 0);
            tlpSingle.Controls.Add(dgvSingle, 0, 1);
            tlpSingle.Dock = DockStyle.Fill;
            tlpSingle.Location = new Point(12, 12);
            tlpSingle.Name = "tlpSingle";
            tlpSingle.RowCount = 2;
            tlpSingle.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpSingle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSingle.Size = new Size(910, 467);
            tlpSingle.TabIndex = 0;

            pnlSearchBar.BackColor = Color.White;
            pnlSearchBar.Controls.Add(lblTargetKey);
            pnlSearchBar.Controls.Add(txtTargetKey);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(btnPickHit);
            pnlSearchBar.Controls.Add(btnPickMiss);
            pnlSearchBar.Dock = DockStyle.Fill;
            pnlSearchBar.Location = new Point(3, 3);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(904, 50);
            pnlSearchBar.TabIndex = 0;

            lblTargetKey.AutoSize = true;
            lblTargetKey.ForeColor = Color.FromArgb(51, 65, 85);
            lblTargetKey.Location = new Point(14, 16);
            lblTargetKey.Name = "lblTargetKey";
            lblTargetKey.Size = new Size(46, 17);
            lblTargetKey.TabIndex = 0;
            lblTargetKey.Text = "Clave:";

            txtTargetKey.Location = new Point(70, 13);
            txtTargetKey.Name = "txtTargetKey";
            txtTargetKey.Size = new Size(140, 25);
            txtTargetKey.TabIndex = 1;
            txtTargetKey.KeyDown += txtTargetKey_KeyDown;

            btnSearch.BackColor = Color.FromArgb(16, 185, 129);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(224, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 30);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Buscar";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            btnPickHit.BackColor = Color.FromArgb(226, 232, 240);
            btnPickHit.Cursor = Cursors.Hand;
            btnPickHit.FlatAppearance.BorderSize = 0;
            btnPickHit.FlatStyle = FlatStyle.Flat;
            btnPickHit.ForeColor = Color.FromArgb(30, 41, 59);
            btnPickHit.Location = new Point(342, 10);
            btnPickHit.Name = "btnPickHit";
            btnPickHit.Size = new Size(140, 30);
            btnPickHit.TabIndex = 3;
            btnPickHit.Text = "Clave Existente";
            btnPickHit.UseVisualStyleBackColor = false;
            btnPickHit.Click += btnPickHit_Click;

            btnPickMiss.BackColor = Color.FromArgb(226, 232, 240);
            btnPickMiss.Cursor = Cursors.Hand;
            btnPickMiss.FlatAppearance.BorderSize = 0;
            btnPickMiss.FlatStyle = FlatStyle.Flat;
            btnPickMiss.ForeColor = Color.FromArgb(30, 41, 59);
            btnPickMiss.Location = new Point(494, 10);
            btnPickMiss.Name = "btnPickMiss";
            btnPickMiss.Size = new Size(145, 30);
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
            headerStyleSingle.Font = new Font("Segoe UI Semibold", 9.5F);
            headerStyleSingle.ForeColor = Color.White;
            dgvSingle.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSingle.ColumnHeadersDefaultCellStyle = headerStyleSingle;
            dgvSingle.ColumnHeadersHeight = 36;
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
            dgvSingle.Location = new Point(3, 62);
            dgvSingle.Name = "dgvSingle";
            dgvSingle.ReadOnly = true;
            dgvSingle.RowHeadersVisible = false;
            dgvSingle.RowTemplate.Height = 34;
            dgvSingle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSingle.Size = new Size(904, 402);
            dgvSingle.TabIndex = 1;

            colSingleAlgoritmo.HeaderText = "Algoritmo";
            colSingleAlgoritmo.Name = "Algoritmo";
            colSingleAlgoritmo.ReadOnly = true;

            colSingleEstado.HeaderText = "Resultado";
            colSingleEstado.Name = "Estado";
            colSingleEstado.ReadOnly = true;

            colSinglePosicion.HeaderText = "Posición / Cubeta";
            colSinglePosicion.Name = "Posicion";
            colSinglePosicion.ReadOnly = true;

            colSingleComparaciones.HeaderText = "Comparaciones";
            colSingleComparaciones.Name = "Comparaciones";
            colSingleComparaciones.ReadOnly = true;

            colSingleIteraciones.HeaderText = "Iteraciones";
            colSingleIteraciones.Name = "Iteraciones";
            colSingleIteraciones.ReadOnly = true;

            colSingleTiempo.HeaderText = "Tiempo (µs)";
            colSingleTiempo.Name = "TiempoUs";
            colSingleTiempo.ReadOnly = true;

            tabMulti.BackColor = Color.FromArgb(248, 250, 252);
            tabMulti.Controls.Add(tlpMulti);
            tabMulti.Location = new Point(4, 30);
            tabMulti.Name = "tabMulti";
            tabMulti.Padding = new Padding(12);
            tabMulti.Size = new Size(934, 491);
            tabMulti.TabIndex = 1;
            tabMulti.Text = "Evaluación Empírica (Multi-N)";

            tlpMulti.ColumnCount = 1;
            tlpMulti.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMulti.Controls.Add(pnlMultiTop, 0, 0);
            tlpMulti.Controls.Add(dgvBenchmark, 0, 1);
            tlpMulti.Controls.Add(pnlCharts, 0, 2);
            tlpMulti.Dock = DockStyle.Fill;
            tlpMulti.Location = new Point(12, 12);
            tlpMulti.Name = "tlpMulti";
            tlpMulti.RowCount = 3;
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tlpMulti.Size = new Size(910, 467);
            tlpMulti.TabIndex = 0;

            pnlMultiTop.BackColor = Color.White;
            pnlMultiTop.Controls.Add(btnRunBenchmark);
            pnlMultiTop.Controls.Add(lblScenario);
            pnlMultiTop.Controls.Add(cmbScenarioFilter);
            pnlMultiTop.Controls.Add(btnExportCsv);
            pnlMultiTop.Controls.Add(lblBenchmarkStatus);
            pnlMultiTop.Dock = DockStyle.Fill;
            pnlMultiTop.Location = new Point(3, 3);
            pnlMultiTop.Name = "pnlMultiTop";
            pnlMultiTop.Size = new Size(904, 46);
            pnlMultiTop.TabIndex = 0;

            btnRunBenchmark.BackColor = Color.FromArgb(37, 99, 235);
            btnRunBenchmark.Cursor = Cursors.Hand;
            btnRunBenchmark.FlatAppearance.BorderSize = 0;
            btnRunBenchmark.FlatStyle = FlatStyle.Flat;
            btnRunBenchmark.ForeColor = Color.White;
            btnRunBenchmark.Location = new Point(12, 8);
            btnRunBenchmark.Name = "btnRunBenchmark";
            btnRunBenchmark.Size = new Size(215, 30);
            btnRunBenchmark.TabIndex = 0;
            btnRunBenchmark.Text = "Ejecutar Experimento (1K–100K)";
            btnRunBenchmark.UseVisualStyleBackColor = false;
            btnRunBenchmark.Click += btnRunBenchmark_Click;

            lblScenario.AutoSize = true;
            lblScenario.ForeColor = Color.FromArgb(51, 65, 85);
            lblScenario.Location = new Point(244, 15);
            lblScenario.Name = "lblScenario";
            lblScenario.Size = new Size(69, 17);
            lblScenario.TabIndex = 1;
            lblScenario.Text = "Escenario:";

            cmbScenarioFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbScenarioFilter.FormattingEnabled = true;
            cmbScenarioFilter.Items.AddRange(new object[]
            {
                "Mixtas (50/50)",
                "Exitosas (Hits)",
                "Fallidas (Misses)",
                "Todos"
            });
            cmbScenarioFilter.Location = new Point(318, 11);
            cmbScenarioFilter.Name = "cmbScenarioFilter";
            cmbScenarioFilter.Size = new Size(150, 25);
            cmbScenarioFilter.TabIndex = 2;
            cmbScenarioFilter.SelectedIndexChanged += cmbScenarioFilter_SelectedIndexChanged;

            btnExportCsv.BackColor = Color.FromArgb(226, 232, 240);
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.Enabled = false;
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.ForeColor = Color.FromArgb(30, 41, 59);
            btnExportCsv.Location = new Point(482, 8);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(115, 30);
            btnExportCsv.TabIndex = 3;
            btnExportCsv.Text = "Exportar CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;

            lblBenchmarkStatus.AutoSize = true;
            lblBenchmarkStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblBenchmarkStatus.Location = new Point(612, 15);
            lblBenchmarkStatus.Name = "lblBenchmarkStatus";
            lblBenchmarkStatus.Size = new Size(125, 17);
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
            dgvBenchmark.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvBenchmark.ColumnHeadersDefaultCellStyle = headerStyleBench;
            dgvBenchmark.ColumnHeadersHeight = 32;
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
            dgvBenchmark.Location = new Point(3, 55);
            dgvBenchmark.Name = "dgvBenchmark";
            dgvBenchmark.ReadOnly = true;
            dgvBenchmark.RowHeadersVisible = false;
            dgvBenchmark.RowTemplate.Height = 28;
            dgvBenchmark.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenchmark.Size = new Size(904, 185);
            dgvBenchmark.TabIndex = 1;

            colBenchN.HeaderText = "N";
            colBenchN.Name = "N";
            colBenchN.ReadOnly = true;

            colBenchEscenario.HeaderText = "Escenario";
            colBenchEscenario.Name = "Escenario";
            colBenchEscenario.ReadOnly = true;

            colBenchAlgoritmo.HeaderText = "Algoritmo";
            colBenchAlgoritmo.Name = "Algoritmo";
            colBenchAlgoritmo.ReadOnly = true;

            colBenchCompAvg.HeaderText = "Comparaciones Prom.";
            colBenchCompAvg.Name = "CompAvg";
            colBenchCompAvg.ReadOnly = true;

            colBenchIterAvg.HeaderText = "Iteraciones Prom.";
            colBenchIterAvg.Name = "IterAvg";
            colBenchIterAvg.ReadOnly = true;

            colBenchTiempoUs.HeaderText = "Tiempo (µs)";
            colBenchTiempoUs.Name = "TiempoUs";
            colBenchTiempoUs.ReadOnly = true;

            pnlCharts.BackColor = Color.White;
            pnlCharts.Dock = DockStyle.Fill;
            pnlCharts.Location = new Point(3, 249);
            pnlCharts.Name = "pnlCharts";
            pnlCharts.Size = new Size(904, 215);
            pnlCharts.TabIndex = 2;
            pnlCharts.Paint += pnlCharts_Paint;
            pnlCharts.Resize += pnlCharts_Resize;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(980, 620);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(860, 540);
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
            tabMulti.ResumeLayout(false);
            tlpMulti.ResumeLayout(false);
            pnlMultiTop.ResumeLayout(false);
            pnlMultiTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmark).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private Panel pnlTop;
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
        private Panel pnlCharts;
    }
}
