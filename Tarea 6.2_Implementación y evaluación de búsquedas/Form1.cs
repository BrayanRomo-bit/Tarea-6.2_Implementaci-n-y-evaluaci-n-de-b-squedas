using System.Drawing.Drawing2D;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Algorithms;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Experiments;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Models;

namespace Tarea_6._2_Implementación_y_evaluación_de_búsquedas
{
    public partial class Form1 : Form
    {
        private DatasetContext? _currentContext;
        private BenchmarkSuiteResult? _lastSuite;

        // Controles superiores de configuración
        private NumericUpDown _nudSize = null!;
        private NumericUpDown _nudQueries = null!;
        private NumericUpDown _nudSeed = null!;
        private NumericUpDown _nudLoadFactor = null!;
        private Button _btnGenerate = null!;
        private Label _lblDatasetSummary = null!;

        // Pestaña 1: Búsqueda individual
        private TextBox _txtTargetKey = null!;
        private Button _btnSearch = null!;
        private Button _btnPickHit = null!;
        private Button _btnPickMiss = null!;
        private DataGridView _dgvSingle = null!;
        private DataGridView _dgvHashDistribution = null!;
        private ListBox _lstPreview = null!;

        // Pestaña 2: Experimento empírico multi-N
        private Button _btnRunBenchmark = null!;
        private Button _btnExportCsv = null!;
        private ComboBox _cmbScenarioFilter = null!;
        private ProgressBar _progressBar = null!;
        private Label _lblBenchmarkStatus = null!;
        private DataGridView _dgvBenchmark = null!;
        private Panel _pnlCharts = null!;

        public Form1()
        {
            InitializeComponent();
            BuildDashboardUi();
            GenerateCurrentDataset();
        }

        private void BuildDashboardUi()
        {
            BackColor = Color.FromArgb(245, 247, 251);
            Font = new Font("Segoe UI", 9.5f);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Padding = new Padding(12)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            // Panel de configuración del conjunto de datos
            var pnlConfig = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12, 8, 12, 8)
            };
            root.Controls.Add(pnlConfig, 0, 0);

            var lblTitle = new Label
            {
                Text = "Evaluación Empírica: Búsqueda Secuencial, Búsqueda Binaria y Tabla Hash",
                Font = new Font("Segoe UI Semibold", 11.5f),
                ForeColor = Color.FromArgb(24, 49, 83),
                Location = new Point(12, 8),
                AutoSize = true
            };
            pnlConfig.Controls.Add(lblTitle);

            int yControls = 40;
            pnlConfig.Controls.Add(MakeLabel("N (datos):", 12, yControls + 3));
            _nudSize = new NumericUpDown
            {
                Location = new Point(84, yControls),
                Width = 95,
                Minimum = 100,
                Maximum = 500_000,
                Increment = 1_000,
                Value = 10_000,
                ThousandsSeparator = true
            };
            pnlConfig.Controls.Add(_nudSize);

            pnlConfig.Controls.Add(MakeLabel("Consultas (Q):", 195, yControls + 3));
            _nudQueries = new NumericUpDown
            {
                Location = new Point(292, yControls),
                Width = 80,
                Minimum = 100,
                Maximum = 10_000,
                Increment = 100,
                Value = 1_000,
                ThousandsSeparator = true
            };
            pnlConfig.Controls.Add(_nudQueries);

            pnlConfig.Controls.Add(MakeLabel("Semilla:", 388, yControls + 3));
            _nudSeed = new NumericUpDown
            {
                Location = new Point(445, yControls),
                Width = 70,
                Minimum = 1,
                Maximum = 999_999,
                Value = 42
            };
            pnlConfig.Controls.Add(_nudSeed);

            pnlConfig.Controls.Add(MakeLabel("Factor α Hash:", 530, yControls + 3));
            _nudLoadFactor = new NumericUpDown
            {
                Location = new Point(628, yControls),
                Width = 65,
                DecimalPlaces = 2,
                Increment = 0.05m,
                Minimum = 0.25m,
                Maximum = 2.00m,
                Value = 0.75m
            };
            pnlConfig.Controls.Add(_nudLoadFactor);

            _btnGenerate = MakePrimaryButton("Generar Conjunto N", 712, yControls - 2, 165, Color.FromArgb(30, 94, 175));
            _btnGenerate.Click += (_, _) => GenerateCurrentDataset();
            pnlConfig.Controls.Add(_btnGenerate);

            _lblDatasetSummary = new Label
            {
                Location = new Point(12, 76),
                Size = new Size(1160, 24),
                ForeColor = Color.FromArgb(65, 82, 105),
                Text = "Listo."
            };
            pnlConfig.Controls.Add(_lblDatasetSummary);

            // Pestañas principales
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(12, 6)
            };
            root.Controls.Add(tabs, 0, 1);

            var tabSingle = new TabPage("1. Búsqueda Individual y Dispersión Hash") { BackColor = Color.FromArgb(245, 247, 251), Padding = new Padding(8) };
            var tabMulti = new TabPage("2. Experimento Empírico Multi-N y Gráficas") { BackColor = Color.FromArgb(245, 247, 251), Padding = new Padding(8) };
            tabs.TabPages.Add(tabSingle);
            tabs.TabPages.Add(tabMulti);

            BuildSingleSearchTab(tabSingle);
            BuildBenchmarkTab(tabMulti);
        }

        private void BuildSingleSearchTab(TabPage tab)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            tab.Controls.Add(layout);

            // Barra de búsqueda
            var pnlSearchBar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            layout.Controls.Add(pnlSearchBar, 0, 0);
            layout.SetColumnSpan(pnlSearchBar, 2);

            pnlSearchBar.Controls.Add(MakeLabel("Clave entera a buscar:", 12, 16));
            _txtTargetKey = new TextBox
            {
                Location = new Point(155, 13),
                Width = 140
            };
            _txtTargetKey.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ExecuteSingleSearch();
                }
            };
            pnlSearchBar.Controls.Add(_txtTargetKey);

            _btnSearch = MakePrimaryButton("Buscar en los 3 Métodos", 310, 10, 185, Color.FromArgb(22, 132, 92));
            _btnSearch.Click += (_, _) => ExecuteSingleSearch();
            pnlSearchBar.Controls.Add(_btnSearch);

            _btnPickHit = MakePrimaryButton("Clave Existente (Hit)", 510, 10, 165, Color.FromArgb(72, 96, 130));
            _btnPickHit.Click += (_, _) => PickRandomKey(existing: true);
            pnlSearchBar.Controls.Add(_btnPickHit);

            _btnPickMiss = MakePrimaryButton("Clave Inexistente (Miss)", 685, 10, 180, Color.FromArgb(145, 78, 78));
            _btnPickMiss.Click += (_, _) => PickRandomKey(existing: false);
            pnlSearchBar.Controls.Add(_btnPickMiss);

            // Tabla comparativa de búsqueda individual
            var grpResults = new GroupBox
            {
                Text = "Comparativa de Búsqueda Individual",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };
            layout.Controls.Add(grpResults, 0, 1);

            var innerLeft = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1
            };
            innerLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            innerLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            grpResults.Controls.Add(innerLeft);

            _dgvSingle = CreateStyledGrid();
            _dgvSingle.Columns.Add("Algoritmo", "Algoritmo");
            _dgvSingle.Columns.Add("Estado", "Resultado");
            _dgvSingle.Columns.Add("Posicion", "Posición / Cubeta");
            _dgvSingle.Columns.Add("Comparaciones", "Comparaciones");
            _dgvSingle.Columns.Add("Iteraciones", "Iteraciones");
            _dgvSingle.Columns.Add("TiempoUs", "Tiempo (µs)");
            innerLeft.Controls.Add(_dgvSingle, 0, 0);

            var grpPreview = new GroupBox
            {
                Text = "Muestra de Datos Aleatorios (primeros 150 elementos: Original vs Ordenado)",
                Dock = DockStyle.Fill,
                Padding = new Padding(6)
            };
            innerLeft.Controls.Add(grpPreview, 0, 1);

            _lstPreview = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9f),
                BorderStyle = BorderStyle.None
            };
            grpPreview.Controls.Add(_lstPreview);

            // Distribución de cadenas de la Tabla Hash
            var grpHash = new GroupBox
            {
                Text = "Distribución de Longitud de Cadenas (Tabla Hash)",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };
            layout.Controls.Add(grpHash, 1, 1);

            _dgvHashDistribution = CreateStyledGrid();
            _dgvHashDistribution.Columns.Add("Longitud", "Longitud Cadena");
            _dgvHashDistribution.Columns.Add("Cubetas", "Cantidad Cubetas");
            _dgvHashDistribution.Columns.Add("Porcentaje", "% del Total");
            grpHash.Controls.Add(_dgvHashDistribution);
        }

        private void BuildBenchmarkTab(TabPage tab)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            tab.Controls.Add(layout);

            // Barra de acciones del experimento
            var pnlTop = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            layout.Controls.Add(pnlTop, 0, 0);

            _btnRunBenchmark = MakePrimaryButton("Ejecutar Experimento (N = 1K a 100K)", 10, 9, 265, Color.FromArgb(30, 94, 175));
            _btnRunBenchmark.Click += async (_, _) => await RunMultiNBenchmarkAsync();
            pnlTop.Controls.Add(_btnRunBenchmark);

            _btnExportCsv = MakePrimaryButton("Exportar CSV", 285, 9, 125, Color.FromArgb(22, 132, 92));
            _btnExportCsv.Enabled = false;
            _btnExportCsv.Click += (_, _) => ExportBenchmarkCsv();
            pnlTop.Controls.Add(_btnExportCsv);

            pnlTop.Controls.Add(MakeLabel("Escenario:", 428, 15));
            _cmbScenarioFilter = new ComboBox
            {
                Location = new Point(496, 12),
                Width = 155,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbScenarioFilter.Items.AddRange(["Todos", "Exitosas (Hits)", "Fallidas (Misses)", "Mixtas (50/50)"]);
            _cmbScenarioFilter.SelectedIndex = 0;
            _cmbScenarioFilter.SelectedIndexChanged += (_, _) => RefreshBenchmarkGridAndCharts();
            pnlTop.Controls.Add(_cmbScenarioFilter);

            _progressBar = new ProgressBar
            {
                Location = new Point(668, 13),
                Size = new Size(190, 22),
                Style = ProgressBarStyle.Continuous
            };
            pnlTop.Controls.Add(_progressBar);

            _lblBenchmarkStatus = new Label
            {
                Location = new Point(870, 15),
                Size = new Size(310, 22),
                ForeColor = Color.FromArgb(65, 82, 105),
                Text = "Presione 'Ejecutar Experimento' para iniciar."
            };
            pnlTop.Controls.Add(_lblBenchmarkStatus);

            // Tabla de resultados
            _dgvBenchmark = CreateStyledGrid();
            _dgvBenchmark.Columns.Add("N", "N");
            _dgvBenchmark.Columns.Add("Escenario", "Escenario");
            _dgvBenchmark.Columns.Add("Algoritmo", "Algoritmo");
            _dgvBenchmark.Columns.Add("CompMin", "Comp. Mín");
            _dgvBenchmark.Columns.Add("CompAvg", "Comp. Prom");
            _dgvBenchmark.Columns.Add("CompMax", "Comp. Máx");
            _dgvBenchmark.Columns.Add("IterAvg", "Iter. Prom");
            _dgvBenchmark.Columns.Add("TiempoUs", "Tiempo Prom (µs)");
            _dgvBenchmark.Columns.Add("TiempoTotal", "Tiempo Lote (ms)");
            layout.Controls.Add(_dgvBenchmark, 0, 1);

            // Panel de gráficas GDI+
            _pnlCharts = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            _pnlCharts.Paint += PnlCharts_Paint;
            _pnlCharts.Resize += (_, _) => _pnlCharts.Invalidate();
            layout.Controls.Add(_pnlCharts, 0, 2);
        }

        private void GenerateCurrentDataset()
        {
            int n = (int)_nudSize.Value;
            int seed = (int)_nudSeed.Value;
            double alpha = (double)_nudLoadFactor.Value;

            _currentContext = ExperimentRunner.GenerateDataset(n, seed, alpha);
            HashTableStats s = _currentContext.Stats;

            _lblDatasetSummary.Text =
                $"N = {n:N0} | Capacidad Hash M (primo) = {s.Capacity:N0} | α real = {s.LoadFactor:F3} | " +
                $"Colisiones = {s.InsertionCollisions:N0} | Cadena máx = {s.MaxChainLength} | " +
                $"Cubetas vacías = {s.EmptyBucketsPercent:F1}% | Ordenamiento = {s.SortTimeMs:F2} ms | Hash Build = {s.BuildTimeMs:F2} ms";

            // Llenar vista previa
            _lstPreview.Items.Clear();
            int previewLimit = Math.Min(150, n);
            for (int i = 0; i < previewLimit; i++)
            {
                _lstPreview.Items.Add($"[{i,3}] Original: {_currentContext.OriginalData[i],10:N0}   |   Ordenado: {_currentContext.SortedData[i],10:N0}");
            }

            // Llenar distribución de cadenas hash
            _dgvHashDistribution.Rows.Clear();
            foreach (KeyValuePair<int, int> kv in s.ChainLengthDistribution)
            {
                double pct = kv.Value * 100.0 / s.Capacity;
                _dgvHashDistribution.Rows.Add(kv.Key, kv.Value.ToString("N0"), $"{pct:F2}%");
            }

            PickRandomKey(existing: true);
        }

        private void PickRandomKey(bool existing)
        {
            if (_currentContext == null) return;

            var rng = new Random();
            if (existing)
            {
                int key = _currentContext.OriginalData[rng.Next(0, _currentContext.DatasetSize)];
                _txtTargetKey.Text = key.ToString();
            }
            else
            {
                int maxRange = _currentContext.DatasetSize * 10;
                int candidate;
                do
                {
                    candidate = rng.Next(1, maxRange);
                } while (_currentContext.KeyLookup.Contains(candidate));
                _txtTargetKey.Text = candidate.ToString();
            }

            ExecuteSingleSearch();
        }

        private void ExecuteSingleSearch()
        {
            if (_currentContext == null) return;

            if (!int.TryParse(_txtTargetKey.Text.Trim(), out int target))
            {
                MessageBox.Show("Ingrese un número entero válido para buscar.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SearchResult seq = SearchAlgorithms.SequentialSearch(_currentContext.OriginalData, target);
            SearchResult bin = SearchAlgorithms.BinarySearch(_currentContext.SortedData, target);
            SearchResult hash = _currentContext.HashTable.Search(target);

            _dgvSingle.Rows.Clear();
            foreach (SearchResult r in new[] { seq, bin, hash })
            {
                string posText = r.BucketIndex.HasValue
                    ? (r.Found ? $"Idx {r.Position:N0} (Cubeta {r.BucketIndex.Value:N0})" : $"— (Cubeta {r.BucketIndex.Value:N0})")
                    : (r.Found ? $"Idx {r.Position:N0}" : "—");

                _dgvSingle.Rows.Add(
                    r.AlgorithmName,
                    r.Found ? "Encontrado" : "No encontrado",
                    posText,
                    r.Comparisons.ToString("N0"),
                    r.Iterations.ToString("N0"),
                    r.ElapsedMicroseconds.ToString("F2"));
            }
        }

        private async Task RunMultiNBenchmarkAsync()
        {
            int queries = (int)_nudQueries.Value;
            int seed = (int)_nudSeed.Value;
            double alpha = (double)_nudLoadFactor.Value;

            _btnRunBenchmark.Enabled = false;
            _btnExportCsv.Enabled = false;
            _progressBar.Value = 0;
            _progressBar.Maximum = ExperimentRunner.DefaultSizes.Length;

            var progress = new Progress<(int CurrentStep, int TotalSteps, int CurrentN)>(p =>
            {
                _progressBar.Value = p.CurrentStep;
                _lblBenchmarkStatus.Text = $"Evaluando N = {p.CurrentN:N0} ({p.CurrentStep}/{p.TotalSteps})...";
            });

            _lastSuite = await Task.Run(() =>
                ExperimentRunner.RunFullBenchmarkSuite(
                    ExperimentRunner.DefaultSizes,
                    queries,
                    seed,
                    alpha,
                    progress));

            _lblBenchmarkStatus.Text = $"Completado: {ExperimentRunner.DefaultSizes.Length} tamaños, Q = {queries:N0}/escenario.";
            _btnRunBenchmark.Enabled = true;
            _btnExportCsv.Enabled = true;
            RefreshBenchmarkGridAndCharts();
        }

        private void RefreshBenchmarkGridAndCharts()
        {
            if (_lastSuite == null) return;

            string selectedScenario = _cmbScenarioFilter.SelectedItem?.ToString() ?? "Todos";
            IEnumerable<ScenarioMetrics> filtered = selectedScenario == "Todos"
                ? _lastSuite.Metrics
                : _lastSuite.Metrics.Where(m => m.Scenario == selectedScenario);

            _dgvBenchmark.Rows.Clear();
            foreach (ScenarioMetrics m in filtered)
            {
                _dgvBenchmark.Rows.Add(
                    m.DatasetSize.ToString("N0"),
                    m.Scenario,
                    m.AlgorithmName,
                    m.MinComparisons.ToString("N0"),
                    m.AvgComparisons.ToString("N2"),
                    m.MaxComparisons.ToString("N0"),
                    m.AvgIterations.ToString("N2"),
                    m.AvgTimeMicroseconds.ToString("F4"),
                    m.TotalTimeMs.ToString("F3"));
            }

            _pnlCharts.Invalidate();
        }

        private void ExportBenchmarkCsv()
        {
            if (_lastSuite == null) return;

            using var dlg = new FolderBrowserDialog
            {
                Description = "Seleccione la carpeta donde guardar benchmark_results.csv y hash_stats.csv"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string metricsPath = Path.Combine(dlg.SelectedPath, "benchmark_results.csv");
                string hashPath = Path.Combine(dlg.SelectedPath, "hash_stats.csv");
                ExperimentRunner.ExportToCsv(_lastSuite, metricsPath, hashPath);
                MessageBox.Show($"Archivos exportados correctamente en:\n{dlg.SelectedPath}", "Exportación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void PnlCharts_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (_lastSuite == null || _lastSuite.Metrics.Count == 0)
            {
                using var fnt = new Font("Segoe UI", 10.5f);
                using var br = new SolidBrush(Color.Gray);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Ejecute el experimento multi-N para visualizar las gráficas comparativas.", fnt, br, _pnlCharts.ClientRectangle, sf);
                return;
            }

            string scenario = _cmbScenarioFilter.SelectedItem?.ToString() ?? "Todos";
            if (scenario == "Todos")
            {
                scenario = "Mixtas (50/50)";
            }

            int halfW = _pnlCharts.Width / 2;
            var leftRect = new Rectangle(12, 10, Math.Max(200, halfW - 20), Math.Max(150, _pnlCharts.Height - 20));
            var rightRect = new Rectangle(halfW + 8, 10, Math.Max(200, halfW - 20), Math.Max(150, _pnlCharts.Height - 20));

            DrawLogComparisonChart(g, leftRect, scenario, useTime: false, $"Comparaciones Promedio vs N ({scenario}) [Escala Log10]");
            DrawLogComparisonChart(g, rightRect, scenario, useTime: true, $"Tiempo Promedio µs vs N ({scenario}) [Escala Log10]");
        }

        private void DrawLogComparisonChart(Graphics g, Rectangle bounds, string scenario, bool useTime, string title)
        {
            using var titleFont = new Font("Segoe UI Semibold", 9.5f);
            using var axisFont = new Font("Segoe UI", 8f);
            using var titleBrush = new SolidBrush(Color.FromArgb(24, 49, 83));
            using var axisBrush = new SolidBrush(Color.FromArgb(90, 100, 115));
            using var gridPen = new Pen(Color.FromArgb(232, 236, 242), 1f);
            using var axisPen = new Pen(Color.FromArgb(160, 170, 185), 1.2f);

            g.DrawString(title, titleFont, titleBrush, bounds.Left, bounds.Top);

            int padL = 62, padR = 16, padT = 46, padB = 34;
            var plot = new Rectangle(bounds.Left + padL, bounds.Top + padT, Math.Max(60, bounds.Width - padL - padR), Math.Max(60, bounds.Height - padT - padB));

            List<ScenarioMetrics> rows = _lastSuite!.Metrics.Where(m => m.Scenario == scenario).ToList();
            int[] sizes = rows.Select(r => r.DatasetSize).Distinct().OrderBy(x => x).ToArray();
            if (sizes.Length < 2) return;

            double GetVal(ScenarioMetrics m) => Math.Max(useTime ? m.AvgTimeMicroseconds : m.AvgComparisons, useTime ? 0.001 : 0.1);
            double minLog = rows.Min(m => Math.Log10(GetVal(m)));
            double maxLog = rows.Max(m => Math.Log10(GetVal(m)));
            minLog = Math.Floor(minLog);
            maxLog = Math.Ceiling(maxLog);
            if (Math.Abs(maxLog - minLog) < 1) maxLog = minLog + 1;

            // Cuadrícula horizontal (potencias de 10)
            for (double lv = minLog; lv <= maxLog; lv += 1.0)
            {
                float y = (float)(plot.Bottom - ((lv - minLog) / (maxLog - minLog)) * plot.Height);
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                double raw = Math.Pow(10, lv);
                string lbl = raw >= 1 ? raw.ToString("N0") : raw.ToString("0.###");
                g.DrawString(lbl, axisFont, axisBrush, bounds.Left + 4, y - 7);
            }

            g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
            g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

            // Etiquetas eje X
            for (int i = 0; i < sizes.Length; i++)
            {
                float x = plot.Left + (i * (float)plot.Width / (sizes.Length - 1));
                g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
                string xLbl = sizes[i] >= 1000 ? $"{sizes[i] / 1000}K" : sizes[i].ToString();
                g.DrawString(xLbl, axisFont, axisBrush, x - 12, plot.Bottom + 6);
            }

            var series = new (string Algo, Color Color)[]
            {
                ("Búsqueda Secuencial", Color.FromArgb(214, 69, 65)),
                ("Búsqueda Binaria", Color.FromArgb(30, 94, 175)),
                ("Tabla Hash (Encadenamiento)", Color.FromArgb(22, 148, 98))
            };

            // Leyenda arriba del gráfico
            float legendX = plot.Left;
            foreach ((string algo, Color color) in series)
            {
                using var br = new SolidBrush(color);
                g.FillRectangle(br, legendX, bounds.Top + 23, 12, 10);
                string shortName = algo.StartsWith("Tabla") ? "Hash" : algo.Replace("Búsqueda ", "");
                g.DrawString(shortName, axisFont, titleBrush, legendX + 15, bounds.Top + 21);
                legendX += 85;
            }

            foreach ((string algo, Color color) in series)
            {
                var pts = new List<PointF>();
                for (int i = 0; i < sizes.Length; i++)
                {
                    ScenarioMetrics? m = rows.FirstOrDefault(r => r.DatasetSize == sizes[i] && r.AlgorithmName == algo);
                    if (m == null) continue;
                    double lv = Math.Log10(GetVal(m));
                    float x = plot.Left + (i * (float)plot.Width / (sizes.Length - 1));
                    float y = (float)(plot.Bottom - ((lv - minLog) / (maxLog - minLog)) * plot.Height);
                    pts.Add(new PointF(x, y));
                }

                if (pts.Count >= 2)
                {
                    using var pen = new Pen(color, 2.2f);
                    g.DrawLines(pen, pts.ToArray());
                }

                using var ptBrush = new SolidBrush(color);
                foreach (PointF p in pts)
                {
                    g.FillEllipse(ptBrush, p.X - 3.5f, p.Y - 3.5f, 7f, 7f);
                }
            }
        }

        private static Label MakeLabel(string text, int x, int y) => new()
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            ForeColor = Color.FromArgb(40, 52, 70)
        };

        private static Button MakePrimaryButton(string text, int x, int y, int width, Color backColor) => new()
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };

        private static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 49, 83);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f);
            grid.ColumnHeadersHeight = 30;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 253);
            return grid;
        }
    }
}
