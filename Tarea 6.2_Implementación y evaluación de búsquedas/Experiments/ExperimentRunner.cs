using System.Diagnostics;
using System.Globalization;
using System.Text;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Algorithms;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Models;

namespace Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Experiments
{
    /// <summary>
    /// Contiene el conjunto de datos generado y las tres estructuras preparadas para evaluación.
    /// </summary>
    public sealed class DatasetContext
    {
        public int DatasetSize { get; init; }
        public int Seed { get; init; }
        public double TargetLoadFactor { get; init; }
        public required int[] OriginalData { get; init; }
        public required int[] SortedData { get; init; }
        public required HashTable HashTable { get; init; }
        public required HashSet<int> KeyLookup { get; init; }
        public required HashTableStats Stats { get; init; }
    }

    /// <summary>
    /// Resultado completo de una corrida de experimentos multi-N.
    /// </summary>
    public sealed class BenchmarkSuiteResult
    {
        public required List<ScenarioMetrics> Metrics { get; init; }
        public required List<HashTableStats> HashStats { get; init; }
        public int QueriesPerScenario { get; init; }
        public int Seed { get; init; }
        public double TargetLoadFactor { get; init; }
    }

    /// <summary>
    /// Diseña y ejecuta los experimentos empíricos sobre conjuntos aleatorios de tamaño N,
    /// evaluando comparaciones, iteraciones, tiempo de ejecución y calidad de dispersión hash.
    /// </summary>
    public static class ExperimentRunner
    {
        public static readonly int[] DefaultSizes = [1_000, 5_000, 10_000, 25_000, 50_000, 100_000];
        private static bool _warmedUp;

        /// <summary>
        /// Genera un arreglo de N enteros aleatorios únicos, ordena una copia para búsqueda binaria
        /// y construye la tabla hash midiendo tiempos de preparación y estadísticas de dispersión.
        /// </summary>
        public static DatasetContext GenerateDataset(int n, int seed = 42, double targetLoadFactor = 0.75)
        {
            if (n < 10)
            {
                n = 10;
            }

            var rng = new Random(seed);
            int maxRange = n <= 100_000_000 ? n * 10 : int.MaxValue;
            var uniqueKeys = new HashSet<int>(n);
            var originalData = new int[n];

            int idx = 0;
            while (idx < n)
            {
                int candidate = rng.Next(1, maxRange);
                if (uniqueKeys.Add(candidate))
                {
                    originalData[idx++] = candidate;
                }
            }

            var sortedData = new int[n];
            Array.Copy(originalData, sortedData, n);
            long sortStart = Stopwatch.GetTimestamp();
            Array.Sort(sortedData);
            double sortTimeMs = (Stopwatch.GetTimestamp() - sortStart) * 1000.0 / Stopwatch.Frequency;

            var hashTable = new HashTable(n, targetLoadFactor);
            long buildStart = Stopwatch.GetTimestamp();
            for (int i = 0; i < n; i++)
            {
                hashTable.Insert(originalData[i], i);
            }
            double buildTimeMs = (Stopwatch.GetTimestamp() - buildStart) * 1000.0 / Stopwatch.Frequency;

            HashTableStats stats = hashTable.ComputeStats(n, buildTimeMs, sortTimeMs);

            return new DatasetContext
            {
                DatasetSize = n,
                Seed = seed,
                TargetLoadFactor = targetLoadFactor,
                OriginalData = originalData,
                SortedData = sortedData,
                HashTable = hashTable,
                KeyLookup = uniqueKeys,
                Stats = stats
            };
        }

        /// <summary>
        /// Construye tres arreglos de consultas representativos (Exitosas, Fallidas y Mixtas 50/50).
        /// </summary>
        public static (int[] Hits, int[] Misses, int[] Mixed) BuildQuerySets(DatasetContext ctx, int queryCount, int seedOffset = 999)
        {
            var rng = new Random(ctx.Seed + seedOffset + ctx.DatasetSize);
            int maxRange = ctx.DatasetSize <= 100_000_000 ? ctx.DatasetSize * 10 : int.MaxValue;

            var hits = new int[queryCount];
            for (int i = 0; i < queryCount; i++)
            {
                hits[i] = ctx.OriginalData[rng.Next(0, ctx.DatasetSize)];
            }

            var misses = new int[queryCount];
            int missIdx = 0;
            while (missIdx < queryCount)
            {
                int candidate = rng.Next(1, maxRange);
                if (!ctx.KeyLookup.Contains(candidate))
                {
                    misses[missIdx++] = candidate;
                }
            }

            var mixed = new int[queryCount];
            int half = queryCount / 2;
            for (int i = 0; i < half; i++)
            {
                mixed[i] = hits[i];
            }
            for (int i = half; i < queryCount; i++)
            {
                mixed[i] = misses[i - half];
            }

            // Mezclar el arreglo mixto para evitar sesgos de orden en caché
            for (int i = mixed.Length - 1; i > 0; i--)
            {
                int j = rng.Next(0, i + 1);
                (mixed[i], mixed[j]) = (mixed[j], mixed[i]);
            }

            return (hits, misses, mixed);
        }

        /// <summary>
        /// Ejecuta el experimento para un único tamaño N y devuelve métricas de los 3 algoritmos en los 3 escenarios.
        /// </summary>
        public static (List<ScenarioMetrics> Metrics, HashTableStats Stats) RunExperimentForSize(
            int n,
            int queriesPerScenario = 1_000,
            int seed = 42,
            double targetLoadFactor = 0.75)
        {
            EnsureWarmup();

            DatasetContext ctx = GenerateDataset(n, seed, targetLoadFactor);
            (int[] hits, int[] misses, int[] mixed) = BuildQuerySets(ctx, queriesPerScenario);

            var scenarios = new (string Name, int[] Queries)[]
            {
                ("Exitosas (Hits)", hits),
                ("Fallidas (Misses)", misses),
                ("Mixtas (50/50)", mixed)
            };

            var metrics = new List<ScenarioMetrics>(scenarios.Length * 3);
            foreach ((string scenarioName, int[] queries) in scenarios)
            {
                metrics.Add(EvaluateSequential(ctx, queries, scenarioName));
                metrics.Add(EvaluateBinary(ctx, queries, scenarioName));
                metrics.Add(EvaluateHash(ctx, queries, scenarioName));
            }

            return (metrics, ctx.Stats);
        }

        /// <summary>
        /// Ejecuta la batería completa para múltiples tamaños N representativos.
        /// </summary>
        public static BenchmarkSuiteResult RunFullBenchmarkSuite(
            int[]? sizes = null,
            int queriesPerScenario = 1_000,
            int seed = 42,
            double targetLoadFactor = 0.75,
            IProgress<(int CurrentStep, int TotalSteps, int CurrentN)>? progress = null)
        {
            EnsureWarmup();

            int[] targetSizes = sizes ?? DefaultSizes;
            var allMetrics = new List<ScenarioMetrics>(targetSizes.Length * 9);
            var allHashStats = new List<HashTableStats>(targetSizes.Length);

            for (int i = 0; i < targetSizes.Length; i++)
            {
                int n = targetSizes[i];
                progress?.Report((i + 1, targetSizes.Length, n));
                (List<ScenarioMetrics> sizeMetrics, HashTableStats hashStats) =
                    RunExperimentForSize(n, queriesPerScenario, seed, targetLoadFactor);

                allMetrics.AddRange(sizeMetrics);
                allHashStats.Add(hashStats);
            }

            return new BenchmarkSuiteResult
            {
                Metrics = allMetrics,
                HashStats = allHashStats,
                QueriesPerScenario = queriesPerScenario,
                Seed = seed,
                TargetLoadFactor = targetLoadFactor
            };
        }

        /// <summary>
        /// Exporta los resultados de la batería de experimentos a archivos CSV limpios.
        /// </summary>
        public static void ExportToCsv(BenchmarkSuiteResult suite, string metricsCsvPath, string hashStatsCsvPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(metricsCsvPath))!);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(hashStatsCsvPath))!);

            var sbMetrics = new StringBuilder();
            sbMetrics.AppendLine("DatasetSize,QueryCount,Scenario,Algorithm,HitsCount,MinComparisons,AvgComparisons,MaxComparisons,MinIterations,AvgIterations,MaxIterations,TotalTimeMs,AvgTimeMicroseconds");

            foreach (ScenarioMetrics m in suite.Metrics)
            {
                sbMetrics.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0},{1},\"{2}\",\"{3}\",{4},{5},{6:F4},{7},{8},{9:F4},{10},{11:F4},{12:F4}",
                    m.DatasetSize,
                    m.QueryCount,
                    m.Scenario,
                    m.AlgorithmName,
                    m.HitsCount,
                    m.MinComparisons,
                    m.AvgComparisons,
                    m.MaxComparisons,
                    m.MinIterations,
                    m.AvgIterations,
                    m.MaxIterations,
                    m.TotalTimeMs,
                    m.AvgTimeMicroseconds));
            }

            File.WriteAllText(metricsCsvPath, sbMetrics.ToString(), new UTF8Encoding(false));

            var sbStats = new StringBuilder();
            sbStats.AppendLine("DatasetSize,Capacity,LoadFactor,InsertionCollisions,EmptyBuckets,EmptyBucketsPercent,MaxChainLength,AvgNonEmptyChainLength,BuildTimeMs,SortTimeMs");

            foreach (HashTableStats s in suite.HashStats)
            {
                sbStats.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0},{1},{2:F4},{3},{4},{5:F2},{6},{7:F4},{8:F4},{9:F4}",
                    s.DatasetSize,
                    s.Capacity,
                    s.LoadFactor,
                    s.InsertionCollisions,
                    s.EmptyBuckets,
                    s.EmptyBucketsPercent,
                    s.MaxChainLength,
                    s.AvgNonEmptyChainLength,
                    s.BuildTimeMs,
                    s.SortTimeMs));
            }

            File.WriteAllText(hashStatsCsvPath, sbStats.ToString(), new UTF8Encoding(false));
        }

        private static ScenarioMetrics EvaluateSequential(DatasetContext ctx, int[] queries, string scenario)
        {
            long minComp = long.MaxValue, maxComp = 0, sumComp = 0;
            long minIter = long.MaxValue, maxIter = 0, sumIter = 0;
            int hitsCount = 0;

            for (int i = 0; i < queries.Length; i++)
            {
                bool found = SearchAlgorithms.SequentialSearchRaw(ctx.OriginalData, queries[i], out long c, out long it);
                if (found) hitsCount++;

                if (c < minComp) minComp = c;
                if (c > maxComp) maxComp = c;
                sumComp += c;

                if (it < minIter) minIter = it;
                if (it > maxIter) maxIter = it;
                sumIter += it;
            }

            int repeats = ctx.DatasetSize <= 5_000 ? 25 : (ctx.DatasetSize <= 25_000 ? 5 : 3);
            int checksum = 0;
            long start = Stopwatch.GetTimestamp();
            for (int r = 0; r < repeats; r++)
            {
                for (int i = 0; i < queries.Length; i++)
                {
                    if (SearchAlgorithms.SequentialSearchRaw(ctx.OriginalData, queries[i], out _, out _))
                    {
                        checksum++;
                    }
                }
            }
            long elapsedTicks = Stopwatch.GetTimestamp() - start;
            GC.KeepAlive(checksum);

            double totalMsForOnePass = (elapsedTicks * 1000.0 / Stopwatch.Frequency) / repeats;
            double avgUs = (totalMsForOnePass * 1000.0) / queries.Length;

            return new ScenarioMetrics
            {
                DatasetSize = ctx.DatasetSize,
                QueryCount = queries.Length,
                Scenario = scenario,
                AlgorithmName = "Búsqueda Secuencial",
                HitsCount = hitsCount,
                MinComparisons = minComp,
                AvgComparisons = (double)sumComp / queries.Length,
                MaxComparisons = maxComp,
                MinIterations = minIter,
                AvgIterations = (double)sumIter / queries.Length,
                MaxIterations = maxIter,
                TotalTimeMs = totalMsForOnePass,
                AvgTimeMicroseconds = avgUs
            };
        }

        private static ScenarioMetrics EvaluateBinary(DatasetContext ctx, int[] queries, string scenario)
        {
            long minComp = long.MaxValue, maxComp = 0, sumComp = 0;
            long minIter = long.MaxValue, maxIter = 0, sumIter = 0;
            int hitsCount = 0;

            for (int i = 0; i < queries.Length; i++)
            {
                bool found = SearchAlgorithms.BinarySearchRaw(ctx.SortedData, queries[i], out long c, out long it);
                if (found) hitsCount++;

                if (c < minComp) minComp = c;
                if (c > maxComp) maxComp = c;
                sumComp += c;

                if (it < minIter) minIter = it;
                if (it > maxIter) maxIter = it;
                sumIter += it;
            }

            const int repeats = 100;
            int checksum = 0;
            long start = Stopwatch.GetTimestamp();
            for (int r = 0; r < repeats; r++)
            {
                for (int i = 0; i < queries.Length; i++)
                {
                    if (SearchAlgorithms.BinarySearchRaw(ctx.SortedData, queries[i], out _, out _))
                    {
                        checksum++;
                    }
                }
            }
            long elapsedTicks = Stopwatch.GetTimestamp() - start;
            GC.KeepAlive(checksum);

            double totalMsForOnePass = (elapsedTicks * 1000.0 / Stopwatch.Frequency) / repeats;
            double avgUs = (totalMsForOnePass * 1000.0) / queries.Length;

            return new ScenarioMetrics
            {
                DatasetSize = ctx.DatasetSize,
                QueryCount = queries.Length,
                Scenario = scenario,
                AlgorithmName = "Búsqueda Binaria",
                HitsCount = hitsCount,
                MinComparisons = minComp,
                AvgComparisons = (double)sumComp / queries.Length,
                MaxComparisons = maxComp,
                MinIterations = minIter,
                AvgIterations = (double)sumIter / queries.Length,
                MaxIterations = maxIter,
                TotalTimeMs = totalMsForOnePass,
                AvgTimeMicroseconds = avgUs
            };
        }

        private static ScenarioMetrics EvaluateHash(DatasetContext ctx, int[] queries, string scenario)
        {
            long minComp = long.MaxValue, maxComp = 0, sumComp = 0;
            long minIter = long.MaxValue, maxIter = 0, sumIter = 0;
            int hitsCount = 0;

            for (int i = 0; i < queries.Length; i++)
            {
                bool found = ctx.HashTable.SearchRaw(queries[i], out long c, out long it);
                if (found) hitsCount++;

                if (c < minComp) minComp = c;
                if (c > maxComp) maxComp = c;
                sumComp += c;

                if (it < minIter) minIter = it;
                if (it > maxIter) maxIter = it;
                sumIter += it;
            }

            const int repeats = 200;
            int checksum = 0;
            long start = Stopwatch.GetTimestamp();
            for (int r = 0; r < repeats; r++)
            {
                for (int i = 0; i < queries.Length; i++)
                {
                    if (ctx.HashTable.SearchRaw(queries[i], out _, out _))
                    {
                        checksum++;
                    }
                }
            }
            long elapsedTicks = Stopwatch.GetTimestamp() - start;
            GC.KeepAlive(checksum);

            double totalMsForOnePass = (elapsedTicks * 1000.0 / Stopwatch.Frequency) / repeats;
            double avgUs = (totalMsForOnePass * 1000.0) / queries.Length;

            return new ScenarioMetrics
            {
                DatasetSize = ctx.DatasetSize,
                QueryCount = queries.Length,
                Scenario = scenario,
                AlgorithmName = "Tabla Hash (Encadenamiento)",
                HitsCount = hitsCount,
                MinComparisons = minComp,
                AvgComparisons = (double)sumComp / queries.Length,
                MaxComparisons = maxComp,
                MinIterations = minIter,
                AvgIterations = (double)sumIter / queries.Length,
                MaxIterations = maxIter,
                TotalTimeMs = totalMsForOnePass,
                AvgTimeMicroseconds = avgUs
            };
        }

        private static void EnsureWarmup()
        {
            if (_warmedUp) return;

            DatasetContext warmCtx = GenerateDataset(200, seed: 7, targetLoadFactor: 0.75);
            int key = warmCtx.OriginalData[100];
            SearchAlgorithms.SequentialSearchRaw(warmCtx.OriginalData, key, out _, out _);
            SearchAlgorithms.BinarySearchRaw(warmCtx.SortedData, key, out _, out _);
            warmCtx.HashTable.SearchRaw(key, out _, out _);
            _warmedUp = true;
        }
    }
}
