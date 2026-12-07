using System.Collections.Generic;

namespace Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Models
{
    public sealed class SearchResult
    {
        public required string AlgorithmName { get; init; }
        public int Target { get; init; }
        public bool Found { get; init; }
        public int Position { get; init; }
        public int? BucketIndex { get; init; }
        public long Comparisons { get; init; }
        public long Iterations { get; init; }
        public double ElapsedMicroseconds { get; init; }
    }

    public sealed class ScenarioMetrics
    {
        public int DatasetSize { get; init; }
        public int QueryCount { get; init; }
        public required string Scenario { get; init; }
        public required string AlgorithmName { get; init; }
        public int HitsCount { get; init; }

        public long MinComparisons { get; init; }
        public double AvgComparisons { get; init; }
        public long MaxComparisons { get; init; }

        public long MinIterations { get; init; }
        public double AvgIterations { get; init; }
        public long MaxIterations { get; init; }

        public double TotalTimeMs { get; init; }
        public double AvgTimeMicroseconds { get; init; }
    }

    public sealed class HashTableStats
    {
        public int DatasetSize { get; init; }
        public int Capacity { get; init; }
        public double LoadFactor { get; init; }
        public long InsertionCollisions { get; init; }
        public int EmptyBuckets { get; init; }
        public double EmptyBucketsPercent { get; init; }
        public int MaxChainLength { get; init; }
        public double AvgNonEmptyChainLength { get; init; }
        public double BuildTimeMs { get; init; }
        public double SortTimeMs { get; init; }
        public IReadOnlyDictionary<int, int> ChainLengthDistribution { get; init; } = new Dictionary<int, int>();
    }
}
