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

        public Form1()
        {
            InitializeComponent();
            cmbScenarioFilter.SelectedIndex = 0;
            GenerateCurrentDataset();
        }

        private void btnGenerate_Click(object? sender, EventArgs e)
        {
            GenerateCurrentDataset();
        }

        private void txtTargetKey_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ExecuteSingleSearch();
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            ExecuteSingleSearch();
        }

        private void btnPickHit_Click(object? sender, EventArgs e)
        {
            PickRandomKey(existing: true);
        }

        private void btnPickMiss_Click(object? sender, EventArgs e)
        {
            PickRandomKey(existing: false);
        }

        private async void btnRunBenchmark_Click(object? sender, EventArgs e)
        {
            await RunMultiNBenchmarkAsync();
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            ExportBenchmarkCsv();
        }

        private void cmbScenarioFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshBenchmarkGridAndCharts();
        }

        private void pnlCharts_Resize(object? sender, EventArgs e)
        {
            pnlCharts.Invalidate();
        }

        private void pnlCharts_Paint(object? sender, PaintEventArgs e)
        {
            DrawBenchmarkCharts(e.Graphics);
        }

        private void GenerateCurrentDataset()
        {
            int n = (int)nudSize.Value;
            int seed = (int)nudSeed.Value;
            double alpha = (double)nudLoadFactor.Value;

            _currentContext = ExperimentRunner.GenerateDataset(n, seed, alpha);
            HashTableStats s = _currentContext.Stats;

            lblDatasetSummary.Text =
                $"N = {n:N0} | Capacidad Hash M (primo) = {s.Capacity:N0} | α real = {s.LoadFactor:F3} | " +
                $"Colisiones = {s.InsertionCollisions:N0} | Cadena máx = {s.MaxChainLength} | " +
                $"Cubetas vacías = {s.EmptyBucketsPercent:F1}% | Ordenamiento = {s.SortTimeMs:F2} ms | Hash Build = {s.BuildTimeMs:F2} ms";

            lstPreview.Items.Clear();
            int previewLimit = Math.Min(150, n);
            for (int i = 0; i < previewLimit; i++)
            {
                lstPreview.Items.Add($"[{i,3}] Original: {_currentContext.OriginalData[i],10:N0}   |   Ordenado: {_currentContext.SortedData[i],10:N0}");
            }

            dgvHashDistribution.Rows.Clear();
            foreach (KeyValuePair<int, int> kv in s.ChainLengthDistribution)
            {
                double pct = kv.Value * 100.0 / s.Capacity;
                dgvHashDistribution.Rows.Add(kv.Key, kv.Value.ToString("N0"), $"{pct:F2}%");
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
                txtTargetKey.Text = key.ToString();
            }
            else
            {
                int maxRange = _currentContext.DatasetSize * 10;
                int candidate;
                do
                {
                    candidate = rng.Next(1, maxRange);
                } while (_currentContext.KeyLookup.Contains(candidate));
                txtTargetKey.Text = candidate.ToString();
            }

            ExecuteSingleSearch();
        }

        private void ExecuteSingleSearch()
        {
            if (_currentContext == null) return;

            if (!int.TryParse(txtTargetKey.Text.Trim(), out int target))
            {
                MessageBox.Show("Ingrese un número entero válido para buscar.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SearchResult seq = SearchAlgorithms.SequentialSearch(_currentContext.OriginalData, target);
            SearchResult bin = SearchAlgorithms.BinarySearch(_currentContext.SortedData, target);
            SearchResult hash = _currentContext.HashTable.Search(target);

            dgvSingle.Rows.Clear();
            foreach (SearchResult r in new[] { seq, bin, hash })
            {
                string posText = r.BucketIndex.HasValue
                    ? (r.Found ? $"Idx {r.Position:N0} (Cubeta {r.BucketIndex.Value:N0})" : $"— (Cubeta {r.BucketIndex.Value:N0})")
                    : (r.Found ? $"Idx {r.Position:N0}" : "—");

                dgvSingle.Rows.Add(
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
            int queries = (int)nudQueries.Value;
            int seed = (int)nudSeed.Value;
            double alpha = (double)nudLoadFactor.Value;

            btnRunBenchmark.Enabled = false;
            btnExportCsv.Enabled = false;
            progressBar.Value = 0;
            progressBar.Maximum = ExperimentRunner.DefaultSizes.Length;

            var progress = new Progress<(int CurrentStep, int TotalSteps, int CurrentN)>(p =>
            {
                progressBar.Value = p.CurrentStep;
                lblBenchmarkStatus.Text = $"Evaluando N = {p.CurrentN:N0} ({p.CurrentStep}/{p.TotalSteps})...";
            });

            _lastSuite = await Task.Run(() =>
                ExperimentRunner.RunFullBenchmarkSuite(
                    ExperimentRunner.DefaultSizes,
                    queries,
                    seed,
                    alpha,
                    progress));

            lblBenchmarkStatus.Text = $"Completado: {ExperimentRunner.DefaultSizes.Length} tamaños, Q = {queries:N0}/escenario.";
            btnRunBenchmark.Enabled = true;
            btnExportCsv.Enabled = true;
            RefreshBenchmarkGridAndCharts();
        }

        private void RefreshBenchmarkGridAndCharts()
        {
            if (_lastSuite == null) return;

            string selectedScenario = cmbScenarioFilter.SelectedItem?.ToString() ?? "Todos";
            IEnumerable<ScenarioMetrics> filtered = selectedScenario == "Todos"
                ? _lastSuite.Metrics
                : _lastSuite.Metrics.Where(m => m.Scenario == selectedScenario);

            dgvBenchmark.Rows.Clear();
            foreach (ScenarioMetrics m in filtered)
            {
                dgvBenchmark.Rows.Add(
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

            pnlCharts.Invalidate();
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

        private void DrawBenchmarkCharts(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (_lastSuite == null || _lastSuite.Metrics.Count == 0)
            {
                using var fnt = new Font("Segoe UI", 10.5f);
                using var br = new SolidBrush(Color.Gray);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Ejecute el experimento multi-N para visualizar las gráficas comparativas.", fnt, br, pnlCharts.ClientRectangle, sf);
                return;
            }

            string scenario = cmbScenarioFilter.SelectedItem?.ToString() ?? "Todos";
            if (scenario == "Todos")
            {
                scenario = "Mixtas (50/50)";
            }

            int halfW = pnlCharts.Width / 2;
            var leftRect = new Rectangle(12, 10, Math.Max(200, halfW - 20), Math.Max(150, pnlCharts.Height - 20));
            var rightRect = new Rectangle(halfW + 8, 10, Math.Max(200, halfW - 20), Math.Max(150, pnlCharts.Height - 20));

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
    }
}
