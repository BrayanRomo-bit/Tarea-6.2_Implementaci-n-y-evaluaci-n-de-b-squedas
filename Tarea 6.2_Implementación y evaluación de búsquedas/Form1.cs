using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Algorithms;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Experiments;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Models;

namespace Tarea_6._2_Implementación_y_evaluación_de_búsquedas
{
    public partial class Form1 : Form
    {
        private DatasetContext? _currentContext;
        private SearchResult[]? _lastSingleResults;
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

        private void picSingleChart_Resize(object? sender, EventArgs e)
        {
            picSingleChart.Invalidate();
        }

        private void picSingleChart_Paint(object? sender, PaintEventArgs e)
        {
            DrawSingleSearchBars(e.Graphics);
        }

        private void picCharts_Resize(object? sender, EventArgs e)
        {
            picCharts.Invalidate();
        }

        private void picCharts_Paint(object? sender, PaintEventArgs e)
        {
            DrawBenchmarkCharts(e.Graphics);
        }

        private void GenerateCurrentDataset()
        {
            int n = (int)nudSize.Value;
            _currentContext = ExperimentRunner.GenerateDataset(n, seed: 42, targetLoadFactor: 0.75);
            HashTableStats s = _currentContext.Stats;

            lblDatasetSummary.Text =
                $"N = {n:N0}   ·   Hash M = {s.Capacity:N0} (primo)   ·   α = {s.LoadFactor:F2}   ·   Colisiones = {s.InsertionCollisions:N0}   ·   Cadena máx = {s.MaxChainLength}";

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
                MessageBox.Show("Ingrese un número entero válido.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SearchResult seq = SearchAlgorithms.SequentialSearch(_currentContext.OriginalData, target);
            SearchResult bin = SearchAlgorithms.BinarySearch(_currentContext.SortedData, target);
            SearchResult hash = _currentContext.HashTable.Search(target);
            _lastSingleResults = [seq, bin, hash];

            dgvSingle.Rows.Clear();
            foreach (SearchResult r in _lastSingleResults)
            {
                string posText = r.BucketIndex.HasValue
                    ? (r.Found ? $"Idx {r.Position:N0} (Cubeta {r.BucketIndex.Value:N0})" : $"Cubeta {r.BucketIndex.Value:N0}")
                    : (r.Found ? $"Idx {r.Position:N0}" : "—");

                int rowIndex = dgvSingle.Rows.Add(
                    r.AlgorithmName,
                    r.Found ? "Encontrado" : "No encontrado",
                    posText,
                    r.Comparisons.ToString("N0"),
                    r.Iterations.ToString("N0"),
                    r.ElapsedMicroseconds.ToString("F2"));

                DataGridViewCell statusCell = dgvSingle.Rows[rowIndex].Cells[1];
                statusCell.Style.ForeColor = r.Found ? Color.FromArgb(5, 150, 105) : Color.FromArgb(185, 28, 28);
                statusCell.Style.Font = new Font("Segoe UI Semibold", 9.25F);
            }

            dgvSingle.ClearSelection();
            picSingleChart.Invalidate();
        }

        private async Task RunMultiNBenchmarkAsync()
        {
            btnRunBenchmark.Enabled = false;
            btnExportCsv.Enabled = false;

            var progress = new Progress<(int CurrentStep, int TotalSteps, int CurrentN)>(p =>
            {
                lblBenchmarkStatus.Text = $"Evaluando N = {p.CurrentN:N0} ({p.CurrentStep}/{p.TotalSteps})...";
            });

            _lastSuite = await Task.Run(() =>
                ExperimentRunner.RunFullBenchmarkSuite(
                    ExperimentRunner.DefaultSizes,
                    queriesPerScenario: 1_000,
                    seed: 42,
                    targetLoadFactor: 0.75,
                    progress));

            lblBenchmarkStatus.Text = "Completado · Q = 1,000 consultas/escenario.";
            btnRunBenchmark.Enabled = true;
            btnExportCsv.Enabled = true;
            RefreshBenchmarkGridAndCharts();
        }

        private void RefreshBenchmarkGridAndCharts()
        {
            if (_lastSuite == null) return;

            string selectedScenario = cmbScenarioFilter.SelectedItem?.ToString() ?? "Mixtas (50/50)";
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
                    m.AvgComparisons.ToString("N2"),
                    m.AvgIterations.ToString("N2"),
                    m.AvgTimeMicroseconds.ToString("F4"));
            }

            dgvBenchmark.ClearSelection();
            picCharts.Invalidate();
        }

        private void ExportBenchmarkCsv()
        {
            if (_lastSuite == null) return;

            using var dlg = new FolderBrowserDialog
            {
                Description = "Seleccione la carpeta donde guardar los CSV"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string metricsPath = Path.Combine(dlg.SelectedPath, "benchmark_results.csv");
                string hashPath = Path.Combine(dlg.SelectedPath, "hash_stats.csv");
                ExperimentRunner.ExportToCsv(_lastSuite, metricsPath, hashPath);
                MessageBox.Show($"Archivos exportados en:\n{dlg.SelectedPath}", "Exportación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DrawSingleSearchBars(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (_lastSingleResults == null || _lastSingleResults.Length == 0)
            {
                return;
            }

            using var titleFont = new Font("Segoe UI Semibold", 10F);
            using var labelFont = new Font("Segoe UI", 9.25F);
            using var valFont = new Font("Segoe UI Semibold", 9.25F);
            using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var subBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
            using var trackBrush = new SolidBrush(Color.FromArgb(241, 245, 249));

            g.DrawString("Comparaciones realizadas en la última búsqueda (escala logarítmica)", titleFont, titleBrush, 20, 16);
            g.DrawString($"Clave buscada: {_lastSingleResults[0].Target:N0}   ·   N = {_currentContext?.DatasetSize ?? 0:N0}", labelFont, subBrush, 20, 38);

            Color[] colors =
            [
                Color.FromArgb(220, 38, 38),
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(5, 150, 105)
            ];

            int leftLabelW = 200;
            int rightValW = 140;
            int barX = 20 + leftLabelW;
            int barMaxW = Math.Max(120, picSingleChart.Width - barX - rightValW - 24);
            double maxLog = Math.Max(1.0, Math.Log10(Math.Max(10, _lastSingleResults.Max(r => r.Comparisons))));

            int y = 76;
            int rowStep = Math.Max(46, (picSingleChart.Height - 92) / 3);
            for (int i = 0; i < _lastSingleResults.Length; i++)
            {
                SearchResult r = _lastSingleResults[i];
                g.DrawString(r.AlgorithmName, labelFont, titleBrush, 20, y + 4);

                int barH = 24;
                g.FillRectangle(trackBrush, barX, y, barMaxW, barH);

                double ratio = r.Comparisons <= 0
                    ? 0.02
                    : (Math.Log10(r.Comparisons + 1) / Math.Log10(Math.Pow(10, maxLog) + 1));
                int fillW = Math.Max(10, (int)(barMaxW * Math.Min(1.0, ratio)));

                using var barBrush = new SolidBrush(colors[i]);
                g.FillRectangle(barBrush, barX, y, fillW, barH);

                string valueText = $"{r.Comparisons:N0} comp. ({r.Iterations:N0} iter.)";
                g.DrawString(valueText, valFont, barBrush, barX + barMaxW + 12, y + 4);
                y += rowStep;
            }
        }

        private void DrawBenchmarkCharts(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (_lastSuite == null || _lastSuite.Metrics.Count == 0)
            {
                using var fnt = new Font("Segoe UI", 10F);
                using var br = new SolidBrush(Color.FromArgb(148, 163, 184));
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Presione 'Ejecutar Experimento (1K–100K)' para visualizar las gráficas comparativas.", fnt, br, picCharts.ClientRectangle, sf);
                return;
            }

            string scenario = cmbScenarioFilter.SelectedItem?.ToString() ?? "Mixtas (50/50)";
            if (scenario == "Todos")
            {
                scenario = "Mixtas (50/50)";
            }

            int halfW = picCharts.Width / 2;
            var leftRect = new Rectangle(16, 12, Math.Max(200, halfW - 26), Math.Max(130, picCharts.Height - 24));
            var rightRect = new Rectangle(halfW + 10, 12, Math.Max(200, halfW - 26), Math.Max(130, picCharts.Height - 24));

            DrawLogComparisonChart(g, leftRect, scenario, useTime: false, "Comparaciones promedio vs N (Log10)");
            DrawLogComparisonChart(g, rightRect, scenario, useTime: true, "Tiempo promedio µs vs N (Log10)");
        }

        private void DrawLogComparisonChart(Graphics g, Rectangle bounds, string scenario, bool useTime, string title)
        {
            using var titleFont = new Font("Segoe UI Semibold", 9.5F);
            using var axisFont = new Font("Segoe UI", 8F);
            using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var axisBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
            using var gridPen = new Pen(Color.FromArgb(241, 245, 249), 1F);
            using var axisPen = new Pen(Color.FromArgb(203, 213, 225), 1.2F);

            g.DrawString(title, titleFont, titleBrush, bounds.Left, bounds.Top);

            int padL = 56, padR = 16, padT = 44, padB = 26;
            var plot = new Rectangle(bounds.Left + padL, bounds.Top + padT, Math.Max(60, bounds.Width - padL - padR), Math.Max(50, bounds.Height - padT - padB));

            List<ScenarioMetrics> rows = _lastSuite!.Metrics.Where(m => m.Scenario == scenario).ToList();
            int[] sizes = rows.Select(r => r.DatasetSize).Distinct().OrderBy(x => x).ToArray();
            if (sizes.Length < 2) return;

            double GetVal(ScenarioMetrics m) => Math.Max(useTime ? m.AvgTimeMicroseconds : m.AvgComparisons, useTime ? 0.001 : 0.1);
            double minLog = Math.Floor(rows.Min(m => Math.Log10(GetVal(m))));
            double maxLog = Math.Ceiling(rows.Max(m => Math.Log10(GetVal(m))));
            if (Math.Abs(maxLog - minLog) < 1) maxLog = minLog + 1;

            for (double lv = minLog; lv <= maxLog; lv += 1.0)
            {
                float y = (float)(plot.Bottom - ((lv - minLog) / (maxLog - minLog)) * plot.Height);
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                double raw = Math.Pow(10, lv);
                string lbl = raw >= 1 ? raw.ToString("N0") : raw.ToString("0.###");
                g.DrawString(lbl, axisFont, axisBrush, bounds.Left + 2, y - 7);
            }

            g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
            g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

            for (int i = 0; i < sizes.Length; i++)
            {
                float x = plot.Left + (i * (float)plot.Width / (sizes.Length - 1));
                string xLbl = sizes[i] >= 1000 ? $"{sizes[i] / 1000}K" : sizes[i].ToString();
                g.DrawString(xLbl, axisFont, axisBrush, x - 11, plot.Bottom + 5);
            }

            var series = new (string Algo, Color Color)[]
            {
                ("Búsqueda Secuencial", Color.FromArgb(220, 38, 38)),
                ("Búsqueda Binaria", Color.FromArgb(37, 99, 235)),
                ("Tabla Hash (Encadenamiento)", Color.FromArgb(5, 150, 105))
            };

            float legendX = plot.Left;
            foreach ((string algo, Color color) in series)
            {
                using var br = new SolidBrush(color);
                g.FillRectangle(br, legendX, bounds.Top + 22, 10, 10);
                string shortName = algo.StartsWith("Tabla") ? "Hash" : algo.Replace("Búsqueda ", "");
                g.DrawString(shortName, axisFont, titleBrush, legendX + 14, bounds.Top + 20);
                legendX += 78;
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
                    using var pen = new Pen(color, 2.4F);
                    g.DrawLines(pen, pts.ToArray());
                }

                using var ptBrush = new SolidBrush(color);
                foreach (PointF p in pts)
                {
                    g.FillEllipse(ptBrush, p.X - 3.5F, p.Y - 3.5F, 7F, 7F);
                }
            }
        }
    }
}
