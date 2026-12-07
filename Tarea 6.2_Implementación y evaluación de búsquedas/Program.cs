using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Experiments;

namespace Tarea_6._2_Implementación_y_evaluación_de_búsquedas
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal de la aplicación.
        /// Soporta ejecución gráfica WinForms y modo --benchmark para exportar resultados empíricos.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && args.Contains("--benchmark", StringComparer.OrdinalIgnoreCase))
            {
                string outDir = Path.Combine(AppContext.BaseDirectory, "benchmark_out");
                int idx = Array.FindIndex(args, a => string.Equals(a, "--out", StringComparison.OrdinalIgnoreCase));
                if (idx >= 0 && idx + 1 < args.Length)
                {
                    outDir = args[idx + 1];
                }

                BenchmarkSuiteResult suite = ExperimentRunner.RunFullBenchmarkSuite(
                    queriesPerScenario: 1_000,
                    seed: 42,
                    targetLoadFactor: 0.75);

                string metricsCsv = Path.Combine(outDir, "benchmark_results.csv");
                string hashCsv = Path.Combine(outDir, "hash_stats.csv");
                ExperimentRunner.ExportToCsv(suite, metricsCsv, hashCsv);
                return 0;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
            return 0;
        }
    }
}
