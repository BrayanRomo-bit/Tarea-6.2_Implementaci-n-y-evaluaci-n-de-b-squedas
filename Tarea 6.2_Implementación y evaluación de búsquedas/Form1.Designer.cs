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
            DataGridViewCellStyle headerStyleHash = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyleHash = new DataGridViewCellStyle();
            DataGridViewCellStyle headerStyleBench = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyleBench = new DataGridViewCellStyle();

            tlpRoot = new TableLayoutPanel();
            pnlConfig = new Panel();
            lblTitle = new Label();
            lblSize = new Label();
            nudSize = new NumericUpDown();
            lblQueries = new Label();
            nudQueries = new NumericUpDown();
            lblSeed = new Label();
            nudSeed = new NumericUpDown();
            lblLoadFactor = new Label();
            nudLoadFactor = new NumericUpDown();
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
            grpResults = new GroupBox();
            tlpSingleLeft = new TableLayoutPanel();
            dgvSingle = new DataGridView();
            colSingleAlgoritmo = new DataGridViewTextBoxColumn();
            colSingleEstado = new DataGridViewTextBoxColumn();
            colSinglePosicion = new DataGridViewTextBoxColumn();
            colSingleComparaciones = new DataGridViewTextBoxColumn();
            colSingleIteraciones = new DataGridViewTextBoxColumn();
            colSingleTiempo = new DataGridViewTextBoxColumn();
            grpPreview = new GroupBox();
            lstPreview = new ListBox();
            grpHash = new GroupBox();
            dgvHashDistribution = new DataGridView();
            colHashLongitud = new DataGridViewTextBoxColumn();
            colHashCubetas = new DataGridViewTextBoxColumn();
            colHashPorcentaje = new DataGridViewTextBoxColumn();
            tabMulti = new TabPage();
            tlpMulti = new TableLayoutPanel();
            pnlMultiTop = new Panel();
            btnRunBenchmark = new Button();
            btnExportCsv = new Button();
            lblScenario = new Label();
            cmbScenarioFilter = new ComboBox();
            progressBar = new ProgressBar();
            lblBenchmarkStatus = new Label();
            dgvBenchmark = new DataGridView();
            colBenchN = new DataGridViewTextBoxColumn();
            colBenchEscenario = new DataGridViewTextBoxColumn();
            colBenchAlgoritmo = new DataGridViewTextBoxColumn();
            colBenchCompMin = new DataGridViewTextBoxColumn();
            colBenchCompAvg = new DataGridViewTextBoxColumn();
            colBenchCompMax = new DataGridViewTextBoxColumn();
            colBenchIterAvg = new DataGridViewTextBoxColumn();
            colBenchTiempoUs = new DataGridViewTextBoxColumn();
            colBenchTiempoTotal = new DataGridViewTextBoxColumn();
            pnlCharts = new Panel();

            tlpRoot.SuspendLayout();
            pnlConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQueries).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLoadFactor).BeginInit();
            tabControlMain.SuspendLayout();
            tabSingle.SuspendLayout();
            tlpSingle.SuspendLayout();
            pnlSearchBar.SuspendLayout();
            grpResults.SuspendLayout();
            tlpSingleLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSingle).BeginInit();
            grpPreview.SuspendLayout();
            grpHash.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHashDistribution).BeginInit();
            tabMulti.SuspendLayout();
            tlpMulti.SuspendLayout();
            pnlMultiTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmark).BeginInit();
            SuspendLayout();

            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(pnlConfig, 0, 0);
            tlpRoot.Controls.Add(tabControlMain, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(12);
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1220, 780);
            tlpRoot.TabIndex = 0;

            pnlConfig.BackColor = Color.White;
            pnlConfig.BorderStyle = BorderStyle.FixedSingle;
            pnlConfig.Controls.Add(lblTitle);
            pnlConfig.Controls.Add(lblSize);
            pnlConfig.Controls.Add(nudSize);
            pnlConfig.Controls.Add(lblQueries);
            pnlConfig.Controls.Add(nudQueries);
            pnlConfig.Controls.Add(lblSeed);
            pnlConfig.Controls.Add(nudSeed);
            pnlConfig.Controls.Add(lblLoadFactor);
            pnlConfig.Controls.Add(nudLoadFactor);
            pnlConfig.Controls.Add(btnGenerate);
            pnlConfig.Controls.Add(lblDatasetSummary);
            pnlConfig.Dock = DockStyle.Fill;
            pnlConfig.Location = new Point(15, 15);
            pnlConfig.Name = "pnlConfig";
            pnlConfig.Padding = new Padding(12, 8, 12, 8);
            pnlConfig.Size = new Size(1190, 106);
            pnlConfig.TabIndex = 0;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 11.5F);
            lblTitle.ForeColor = Color.FromArgb(24, 49, 83);
            lblTitle.Location = new Point(12, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(575, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Evaluación Empírica: Búsqueda Secuencial, Búsqueda Binaria y Tabla Hash";

            lblSize.AutoSize = true;
            lblSize.ForeColor = Color.FromArgb(40, 52, 70);
            lblSize.Location = new Point(12, 43);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(63, 17);
            lblSize.TabIndex = 1;
            lblSize.Text = "N (datos):";

            nudSize.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSize.Location = new Point(84, 40);
            nudSize.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
            nudSize.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudSize.Name = "nudSize";
            nudSize.Size = new Size(95, 24);
            nudSize.TabIndex = 2;
            nudSize.ThousandsSeparator = true;
            nudSize.Value = new decimal(new int[] { 10000, 0, 0, 0 });

            lblQueries.AutoSize = true;
            lblQueries.ForeColor = Color.FromArgb(40, 52, 70);
            lblQueries.Location = new Point(195, 43);
            lblQueries.Name = "lblQueries";
            lblQueries.Size = new Size(91, 17);
            lblQueries.TabIndex = 3;
            lblQueries.Text = "Consultas (Q):";

            nudQueries.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudQueries.Location = new Point(292, 40);
            nudQueries.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudQueries.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudQueries.Name = "nudQueries";
            nudQueries.Size = new Size(80, 24);
            nudQueries.TabIndex = 4;
            nudQueries.ThousandsSeparator = true;
            nudQueries.Value = new decimal(new int[] { 1000, 0, 0, 0 });

            lblSeed.AutoSize = true;
            lblSeed.ForeColor = Color.FromArgb(40, 52, 70);
            lblSeed.Location = new Point(388, 43);
            lblSeed.Name = "lblSeed";
            lblSeed.Size = new Size(51, 17);
            lblSeed.TabIndex = 5;
            lblSeed.Text = "Semilla:";

            nudSeed.Location = new Point(445, 40);
            nudSeed.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudSeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSeed.Name = "nudSeed";
            nudSeed.Size = new Size(70, 24);
            nudSeed.TabIndex = 6;
            nudSeed.Value = new decimal(new int[] { 42, 0, 0, 0 });

            lblLoadFactor.AutoSize = true;
            lblLoadFactor.ForeColor = Color.FromArgb(40, 52, 70);
            lblLoadFactor.Location = new Point(530, 43);
            lblLoadFactor.Name = "lblLoadFactor";
            lblLoadFactor.Size = new Size(93, 17);
            lblLoadFactor.TabIndex = 7;
            lblLoadFactor.Text = "Factor α Hash:";

            nudLoadFactor.DecimalPlaces = 2;
            nudLoadFactor.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            nudLoadFactor.Location = new Point(628, 40);
            nudLoadFactor.Maximum = new decimal(new int[] { 200, 0, 0, 131072 });
            nudLoadFactor.Minimum = new decimal(new int[] { 25, 0, 0, 131072 });
            nudLoadFactor.Name = "nudLoadFactor";
            nudLoadFactor.Size = new Size(65, 24);
            nudLoadFactor.TabIndex = 8;
            nudLoadFactor.Value = new decimal(new int[] { 75, 0, 0, 131072 });

            btnGenerate.BackColor = Color.FromArgb(30, 94, 175);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(712, 38);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(165, 30);
            btnGenerate.TabIndex = 9;
            btnGenerate.Text = "Generar Conjunto N";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;

            lblDatasetSummary.ForeColor = Color.FromArgb(65, 82, 105);
            lblDatasetSummary.Location = new Point(12, 76);
            lblDatasetSummary.Name = "lblDatasetSummary";
            lblDatasetSummary.Size = new Size(1160, 24);
            lblDatasetSummary.TabIndex = 10;
            lblDatasetSummary.Text = "Listo.";

            tabControlMain.Controls.Add(tabSingle);
            tabControlMain.Controls.Add(tabMulti);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(15, 127);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.Padding = new Point(12, 6);
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1190, 638);
            tabControlMain.TabIndex = 1;

            tabSingle.BackColor = Color.FromArgb(245, 247, 251);
            tabSingle.Controls.Add(tlpSingle);
            tabSingle.Location = new Point(4, 30);
            tabSingle.Name = "tabSingle";
            tabSingle.Padding = new Padding(8);
            tabSingle.Size = new Size(1182, 604);
            tabSingle.TabIndex = 0;
            tabSingle.Text = "1. Búsqueda Individual y Dispersión Hash";

            tlpSingle.ColumnCount = 2;
            tlpSingle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpSingle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpSingle.Controls.Add(pnlSearchBar, 0, 0);
            tlpSingle.Controls.Add(grpResults, 0, 1);
            tlpSingle.Controls.Add(grpHash, 1, 1);
            tlpSingle.Dock = DockStyle.Fill;
            tlpSingle.Location = new Point(8, 8);
            tlpSingle.Name = "tlpSingle";
            tlpSingle.RowCount = 2;
            tlpSingle.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpSingle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSingle.Size = new Size(1166, 588);
            tlpSingle.TabIndex = 0;

            pnlSearchBar.BackColor = Color.White;
            pnlSearchBar.BorderStyle = BorderStyle.FixedSingle;
            tlpSingle.SetColumnSpan(pnlSearchBar, 2);
            pnlSearchBar.Controls.Add(lblTargetKey);
            pnlSearchBar.Controls.Add(txtTargetKey);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(btnPickHit);
            pnlSearchBar.Controls.Add(btnPickMiss);
            pnlSearchBar.Dock = DockStyle.Fill;
            pnlSearchBar.Location = new Point(3, 3);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(1160, 50);
            pnlSearchBar.TabIndex = 0;

            lblTargetKey.AutoSize = true;
            lblTargetKey.ForeColor = Color.FromArgb(40, 52, 70);
            lblTargetKey.Location = new Point(12, 16);
            lblTargetKey.Name = "lblTargetKey";
            lblTargetKey.Size = new Size(134, 17);
            lblTargetKey.TabIndex = 0;
            lblTargetKey.Text = "Clave entera a buscar:";

            txtTargetKey.Location = new Point(155, 13);
            txtTargetKey.Name = "txtTargetKey";
            txtTargetKey.Size = new Size(140, 24);
            txtTargetKey.TabIndex = 1;
            txtTargetKey.KeyDown += txtTargetKey_KeyDown;

            btnSearch.BackColor = Color.FromArgb(22, 132, 92);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(310, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(185, 30);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Buscar en los 3 Métodos";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            btnPickHit.BackColor = Color.FromArgb(72, 96, 130);
            btnPickHit.Cursor = Cursors.Hand;
            btnPickHit.FlatStyle = FlatStyle.Flat;
            btnPickHit.ForeColor = Color.White;
            btnPickHit.Location = new Point(510, 10);
            btnPickHit.Name = "btnPickHit";
            btnPickHit.Size = new Size(165, 30);
            btnPickHit.TabIndex = 3;
            btnPickHit.Text = "Clave Existente (Hit)";
            btnPickHit.UseVisualStyleBackColor = false;
            btnPickHit.Click += btnPickHit_Click;

            btnPickMiss.BackColor = Color.FromArgb(145, 78, 78);
            btnPickMiss.Cursor = Cursors.Hand;
            btnPickMiss.FlatStyle = FlatStyle.Flat;
            btnPickMiss.ForeColor = Color.White;
            btnPickMiss.Location = new Point(685, 10);
            btnPickMiss.Name = "btnPickMiss";
            btnPickMiss.Size = new Size(180, 30);
            btnPickMiss.TabIndex = 4;
            btnPickMiss.Text = "Clave Inexistente (Miss)";
            btnPickMiss.UseVisualStyleBackColor = false;
            btnPickMiss.Click += btnPickMiss_Click;

            grpResults.BackColor = Color.White;
            grpResults.Controls.Add(tlpSingleLeft);
            grpResults.Dock = DockStyle.Fill;
            grpResults.Location = new Point(3, 59);
            grpResults.Name = "grpResults";
            grpResults.Padding = new Padding(8);
            grpResults.Size = new Size(716, 526);
            grpResults.TabIndex = 1;
            grpResults.TabStop = false;
            grpResults.Text = "Comparativa de Búsqueda Individual";

            tlpSingleLeft.ColumnCount = 1;
            tlpSingleLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSingleLeft.Controls.Add(dgvSingle, 0, 0);
            tlpSingleLeft.Controls.Add(grpPreview, 0, 1);
            tlpSingleLeft.Dock = DockStyle.Fill;
            tlpSingleLeft.Location = new Point(8, 22);
            tlpSingleLeft.Name = "tlpSingleLeft";
            tlpSingleLeft.RowCount = 2;
            tlpSingleLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tlpSingleLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tlpSingleLeft.Size = new Size(700, 496);
            tlpSingleLeft.TabIndex = 0;

            dgvSingle.AllowUserToAddRows = false;
            dgvSingle.AllowUserToDeleteRows = false;
            altStyleSingle.BackColor = Color.FromArgb(247, 249, 253);
            dgvSingle.AlternatingRowsDefaultCellStyle = altStyleSingle;
            dgvSingle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSingle.BackgroundColor = Color.White;
            dgvSingle.BorderStyle = BorderStyle.FixedSingle;
            headerStyleSingle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleSingle.BackColor = Color.FromArgb(24, 49, 83);
            headerStyleSingle.Font = new Font("Segoe UI Semibold", 9F);
            headerStyleSingle.ForeColor = Color.White;
            dgvSingle.ColumnHeadersDefaultCellStyle = headerStyleSingle;
            dgvSingle.ColumnHeadersHeight = 30;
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
            dgvSingle.Location = new Point(3, 3);
            dgvSingle.Name = "dgvSingle";
            dgvSingle.ReadOnly = true;
            dgvSingle.RowHeadersVisible = false;
            dgvSingle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSingle.Size = new Size(694, 232);
            dgvSingle.TabIndex = 0;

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

            grpPreview.Controls.Add(lstPreview);
            grpPreview.Dock = DockStyle.Fill;
            grpPreview.Location = new Point(3, 241);
            grpPreview.Name = "grpPreview";
            grpPreview.Padding = new Padding(6);
            grpPreview.Size = new Size(694, 252);
            grpPreview.TabIndex = 1;
            grpPreview.TabStop = false;
            grpPreview.Text = "Muestra de Datos Aleatorios (primeros 150 elementos: Original vs Ordenado)";

            lstPreview.BorderStyle = BorderStyle.None;
            lstPreview.Dock = DockStyle.Fill;
            lstPreview.Font = new Font("Consolas", 9F);
            lstPreview.FormattingEnabled = true;
            lstPreview.ItemHeight = 14;
            lstPreview.Location = new Point(6, 20);
            lstPreview.Name = "lstPreview";
            lstPreview.Size = new Size(682, 226);
            lstPreview.TabIndex = 0;

            grpHash.BackColor = Color.White;
            grpHash.Controls.Add(dgvHashDistribution);
            grpHash.Dock = DockStyle.Fill;
            grpHash.Location = new Point(725, 59);
            grpHash.Name = "grpHash";
            grpHash.Padding = new Padding(8);
            grpHash.Size = new Size(438, 526);
            grpHash.TabIndex = 2;
            grpHash.TabStop = false;
            grpHash.Text = "Distribución de Longitud de Cadenas (Tabla Hash)";

            dgvHashDistribution.AllowUserToAddRows = false;
            dgvHashDistribution.AllowUserToDeleteRows = false;
            altStyleHash.BackColor = Color.FromArgb(247, 249, 253);
            dgvHashDistribution.AlternatingRowsDefaultCellStyle = altStyleHash;
            dgvHashDistribution.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHashDistribution.BackgroundColor = Color.White;
            dgvHashDistribution.BorderStyle = BorderStyle.FixedSingle;
            headerStyleHash.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleHash.BackColor = Color.FromArgb(24, 49, 83);
            headerStyleHash.Font = new Font("Segoe UI Semibold", 9F);
            headerStyleHash.ForeColor = Color.White;
            dgvHashDistribution.ColumnHeadersDefaultCellStyle = headerStyleHash;
            dgvHashDistribution.ColumnHeadersHeight = 30;
            dgvHashDistribution.Columns.AddRange(new DataGridViewColumn[]
            {
                colHashLongitud,
                colHashCubetas,
                colHashPorcentaje
            });
            dgvHashDistribution.Dock = DockStyle.Fill;
            dgvHashDistribution.EnableHeadersVisualStyles = false;
            dgvHashDistribution.Location = new Point(8, 22);
            dgvHashDistribution.Name = "dgvHashDistribution";
            dgvHashDistribution.ReadOnly = true;
            dgvHashDistribution.RowHeadersVisible = false;
            dgvHashDistribution.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHashDistribution.Size = new Size(422, 496);
            dgvHashDistribution.TabIndex = 0;

            colHashLongitud.HeaderText = "Longitud Cadena";
            colHashLongitud.Name = "Longitud";
            colHashLongitud.ReadOnly = true;

            colHashCubetas.HeaderText = "Cantidad Cubetas";
            colHashCubetas.Name = "Cubetas";
            colHashCubetas.ReadOnly = true;

            colHashPorcentaje.HeaderText = "% del Total";
            colHashPorcentaje.Name = "Porcentaje";
            colHashPorcentaje.ReadOnly = true;

            tabMulti.BackColor = Color.FromArgb(245, 247, 251);
            tabMulti.Controls.Add(tlpMulti);
            tabMulti.Location = new Point(4, 30);
            tabMulti.Name = "tabMulti";
            tabMulti.Padding = new Padding(8);
            tabMulti.Size = new Size(1182, 604);
            tabMulti.TabIndex = 1;
            tabMulti.Text = "2. Experimento Empírico Multi-N y Gráficas";

            tlpMulti.ColumnCount = 1;
            tlpMulti.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMulti.Controls.Add(pnlMultiTop, 0, 0);
            tlpMulti.Controls.Add(dgvBenchmark, 0, 1);
            tlpMulti.Controls.Add(pnlCharts, 0, 2);
            tlpMulti.Dock = DockStyle.Fill;
            tlpMulti.Location = new Point(8, 8);
            tlpMulti.Name = "tlpMulti";
            tlpMulti.RowCount = 3;
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tlpMulti.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tlpMulti.Size = new Size(1166, 588);
            tlpMulti.TabIndex = 0;

            pnlMultiTop.BackColor = Color.White;
            pnlMultiTop.BorderStyle = BorderStyle.FixedSingle;
            pnlMultiTop.Controls.Add(btnRunBenchmark);
            pnlMultiTop.Controls.Add(btnExportCsv);
            pnlMultiTop.Controls.Add(lblScenario);
            pnlMultiTop.Controls.Add(cmbScenarioFilter);
            pnlMultiTop.Controls.Add(progressBar);
            pnlMultiTop.Controls.Add(lblBenchmarkStatus);
            pnlMultiTop.Dock = DockStyle.Fill;
            pnlMultiTop.Location = new Point(3, 3);
            pnlMultiTop.Name = "pnlMultiTop";
            pnlMultiTop.Size = new Size(1160, 46);
            pnlMultiTop.TabIndex = 0;

            btnRunBenchmark.BackColor = Color.FromArgb(30, 94, 175);
            btnRunBenchmark.Cursor = Cursors.Hand;
            btnRunBenchmark.FlatStyle = FlatStyle.Flat;
            btnRunBenchmark.ForeColor = Color.White;
            btnRunBenchmark.Location = new Point(10, 9);
            btnRunBenchmark.Name = "btnRunBenchmark";
            btnRunBenchmark.Size = new Size(265, 30);
            btnRunBenchmark.TabIndex = 0;
            btnRunBenchmark.Text = "Ejecutar Experimento (N = 1K a 100K)";
            btnRunBenchmark.UseVisualStyleBackColor = false;
            btnRunBenchmark.Click += btnRunBenchmark_Click;

            btnExportCsv.BackColor = Color.FromArgb(22, 132, 92);
            btnExportCsv.Cursor = Cursors.Hand;
            btnExportCsv.Enabled = false;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Location = new Point(285, 9);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(125, 30);
            btnExportCsv.TabIndex = 1;
            btnExportCsv.Text = "Exportar CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;

            lblScenario.AutoSize = true;
            lblScenario.ForeColor = Color.FromArgb(40, 52, 70);
            lblScenario.Location = new Point(428, 15);
            lblScenario.Name = "lblScenario";
            lblScenario.Size = new Size(65, 17);
            lblScenario.TabIndex = 2;
            lblScenario.Text = "Escenario:";

            cmbScenarioFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbScenarioFilter.FormattingEnabled = true;
            cmbScenarioFilter.Items.AddRange(new object[]
            {
                "Todos",
                "Exitosas (Hits)",
                "Fallidas (Misses)",
                "Mixtas (50/50)"
            });
            cmbScenarioFilter.Location = new Point(496, 12);
            cmbScenarioFilter.Name = "cmbScenarioFilter";
            cmbScenarioFilter.Size = new Size(155, 24);
            cmbScenarioFilter.TabIndex = 3;
            cmbScenarioFilter.SelectedIndexChanged += cmbScenarioFilter_SelectedIndexChanged;

            progressBar.Location = new Point(668, 13);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(190, 22);
            progressBar.TabIndex = 4;

            lblBenchmarkStatus.ForeColor = Color.FromArgb(65, 82, 105);
            lblBenchmarkStatus.Location = new Point(870, 15);
            lblBenchmarkStatus.Name = "lblBenchmarkStatus";
            lblBenchmarkStatus.Size = new Size(310, 22);
            lblBenchmarkStatus.TabIndex = 5;
            lblBenchmarkStatus.Text = "Presione 'Ejecutar Experimento' para iniciar.";

            dgvBenchmark.AllowUserToAddRows = false;
            dgvBenchmark.AllowUserToDeleteRows = false;
            altStyleBench.BackColor = Color.FromArgb(247, 249, 253);
            dgvBenchmark.AlternatingRowsDefaultCellStyle = altStyleBench;
            dgvBenchmark.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenchmark.BackgroundColor = Color.White;
            dgvBenchmark.BorderStyle = BorderStyle.FixedSingle;
            headerStyleBench.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyleBench.BackColor = Color.FromArgb(24, 49, 83);
            headerStyleBench.Font = new Font("Segoe UI Semibold", 9F);
            headerStyleBench.ForeColor = Color.White;
            dgvBenchmark.ColumnHeadersDefaultCellStyle = headerStyleBench;
            dgvBenchmark.ColumnHeadersHeight = 30;
            dgvBenchmark.Columns.AddRange(new DataGridViewColumn[]
            {
                colBenchN,
                colBenchEscenario,
                colBenchAlgoritmo,
                colBenchCompMin,
                colBenchCompAvg,
                colBenchCompMax,
                colBenchIterAvg,
                colBenchTiempoUs,
                colBenchTiempoTotal
            });
            dgvBenchmark.Dock = DockStyle.Fill;
            dgvBenchmark.EnableHeadersVisualStyles = false;
            dgvBenchmark.Location = new Point(3, 55);
            dgvBenchmark.Name = "dgvBenchmark";
            dgvBenchmark.ReadOnly = true;
            dgvBenchmark.RowHeadersVisible = false;
            dgvBenchmark.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenchmark.Size = new Size(1160, 251);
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

            colBenchCompMin.HeaderText = "Comp. Mín";
            colBenchCompMin.Name = "CompMin";
            colBenchCompMin.ReadOnly = true;

            colBenchCompAvg.HeaderText = "Comp. Prom";
            colBenchCompAvg.Name = "CompAvg";
            colBenchCompAvg.ReadOnly = true;

            colBenchCompMax.HeaderText = "Comp. Máx";
            colBenchCompMax.Name = "CompMax";
            colBenchCompMax.ReadOnly = true;

            colBenchIterAvg.HeaderText = "Iter. Prom";
            colBenchIterAvg.Name = "IterAvg";
            colBenchIterAvg.ReadOnly = true;

            colBenchTiempoUs.HeaderText = "Tiempo Prom (µs)";
            colBenchTiempoUs.Name = "TiempoUs";
            colBenchTiempoUs.ReadOnly = true;

            colBenchTiempoTotal.HeaderText = "Tiempo Lote (ms)";
            colBenchTiempoTotal.Name = "TiempoTotal";
            colBenchTiempoTotal.ReadOnly = true;

            pnlCharts.BackColor = Color.White;
            pnlCharts.BorderStyle = BorderStyle.FixedSingle;
            pnlCharts.Dock = DockStyle.Fill;
            pnlCharts.Location = new Point(3, 312);
            pnlCharts.Name = "pnlCharts";
            pnlCharts.Size = new Size(1160, 273);
            pnlCharts.TabIndex = 2;
            pnlCharts.Paint += pnlCharts_Paint;
            pnlCharts.Resize += pnlCharts_Resize;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 251);
            ClientSize = new Size(1220, 780);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1020, 680);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tarea 6.2 — Implementación y Evaluación Empírica de Búsquedas";

            tlpRoot.ResumeLayout(false);
            pnlConfig.ResumeLayout(false);
            pnlConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQueries).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLoadFactor).EndInit();
            tabControlMain.ResumeLayout(false);
            tabSingle.ResumeLayout(false);
            tlpSingle.ResumeLayout(false);
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            grpResults.ResumeLayout(false);
            tlpSingleLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSingle).EndInit();
            grpPreview.ResumeLayout(false);
            grpHash.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHashDistribution).EndInit();
            tabMulti.ResumeLayout(false);
            tlpMulti.ResumeLayout(false);
            pnlMultiTop.ResumeLayout(false);
            pnlMultiTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmark).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private Panel pnlConfig;
        private Label lblTitle;
        private Label lblSize;
        private NumericUpDown nudSize;
        private Label lblQueries;
        private NumericUpDown nudQueries;
        private Label lblSeed;
        private NumericUpDown nudSeed;
        private Label lblLoadFactor;
        private NumericUpDown nudLoadFactor;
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
        private GroupBox grpResults;
        private TableLayoutPanel tlpSingleLeft;
        private DataGridView dgvSingle;
        private DataGridViewTextBoxColumn colSingleAlgoritmo;
        private DataGridViewTextBoxColumn colSingleEstado;
        private DataGridViewTextBoxColumn colSinglePosicion;
        private DataGridViewTextBoxColumn colSingleComparaciones;
        private DataGridViewTextBoxColumn colSingleIteraciones;
        private DataGridViewTextBoxColumn colSingleTiempo;
        private GroupBox grpPreview;
        private ListBox lstPreview;
        private GroupBox grpHash;
        private DataGridView dgvHashDistribution;
        private DataGridViewTextBoxColumn colHashLongitud;
        private DataGridViewTextBoxColumn colHashCubetas;
        private DataGridViewTextBoxColumn colHashPorcentaje;
        private TabPage tabMulti;
        private TableLayoutPanel tlpMulti;
        private Panel pnlMultiTop;
        private Button btnRunBenchmark;
        private Button btnExportCsv;
        private Label lblScenario;
        private ComboBox cmbScenarioFilter;
        private ProgressBar progressBar;
        private Label lblBenchmarkStatus;
        private DataGridView dgvBenchmark;
        private DataGridViewTextBoxColumn colBenchN;
        private DataGridViewTextBoxColumn colBenchEscenario;
        private DataGridViewTextBoxColumn colBenchAlgoritmo;
        private DataGridViewTextBoxColumn colBenchCompMin;
        private DataGridViewTextBoxColumn colBenchCompAvg;
        private DataGridViewTextBoxColumn colBenchCompMax;
        private DataGridViewTextBoxColumn colBenchIterAvg;
        private DataGridViewTextBoxColumn colBenchTiempoUs;
        private DataGridViewTextBoxColumn colBenchTiempoTotal;
        private Panel pnlCharts;
    }
}
