using System.Diagnostics;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Models;

namespace Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Algorithms
{
    /// <summary>
    /// Implementación propia de una Tabla Hash con resolución de colisiones por encadenamiento separado
    /// y función de dispersión modular sobre capacidad prima: h(k) = (k &amp; 0x7FFFFFFF) % M.
    /// </summary>
    public sealed class HashTable
    {
        private sealed class HashNode
        {
            public int Key { get; }
            public int OriginalIndex { get; set; }
            public HashNode? Next { get; set; }

            public HashNode(int key, int originalIndex, HashNode? next = null)
            {
                Key = key;
                OriginalIndex = originalIndex;
                Next = next;
            }
        }

        private readonly HashNode?[] _buckets;

        /// <summary>
        /// Número de cubetas (M), seleccionado como el siguiente número primo >= ceil(N / factorDeCarga).
        /// </summary>
        public int Capacity { get; }

        /// <summary>
        /// Cantidad total de elementos únicos almacenados en la tabla.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Total de colisiones ocurridas al insertar en cubetas que ya contenían al menos un nodo.
        /// </summary>
        public long InsertionCollisions { get; private set; }

        public HashTable(int expectedItems, double targetLoadFactor = 0.75)
        {
            if (expectedItems < 1)
            {
                expectedItems = 1;
            }

            if (targetLoadFactor <= 0.1 || targetLoadFactor > 4.0)
            {
                targetLoadFactor = 0.75;
            }

            int rawCapacity = (int)Math.Ceiling(expectedItems / targetLoadFactor);
            Capacity = NextPrime(Math.Max(11, rawCapacity));
            _buckets = new HashNode?[Capacity];
        }

        /// <summary>
        /// Función de dispersión por método de la división sobre módulo primo.
        /// Garantiza índice no negativo en [0, Capacity - 1] incluso para enteros negativos.
        /// </summary>
        public int Hash(int key)
        {
            return (key & 0x7FFFFFFF) % Capacity;
        }

        /// <summary>
        /// Inserta una clave y su índice original en la tabla hash.
        /// Si la clave ya existe, actualiza su índice; si la cubeta estaba ocupada, registra una colisión.
        /// </summary>
        public void Insert(int key, int originalIndex)
        {
            int bucket = Hash(key);
            HashNode? current = _buckets[bucket];

            if (current != null)
            {
                // Verificar si la clave ya existe en la cadena
                while (current != null)
                {
                    if (current.Key == key)
                    {
                        current.OriginalIndex = originalIndex;
                        return;
                    }
                    current = current.Next;
                }

                // Hubo colisión con elementos existentes en la cubeta
                InsertionCollisions++;
            }

            // Inserción al frente de la lista enlazada de la cubeta (O(1))
            _buckets[bucket] = new HashNode(key, originalIndex, _buckets[bucket]);
            Count++;
        }

        /// <summary>
        /// Busca una clave en la tabla hash registrando comparaciones, iteraciones en la cubeta y tiempo.
        /// </summary>
        public SearchResult Search(int target)
        {
            long comparisons = 0;
            long iterations = 0;
            long startTicks = Stopwatch.GetTimestamp();

            int bucket = Hash(target);
            HashNode? current = _buckets[bucket];
            int foundIndex = -1;

            while (current != null)
            {
                iterations++;
                comparisons++;
                if (current.Key == target)
                {
                    foundIndex = current.OriginalIndex;
                    break;
                }
                current = current.Next;
            }

            long elapsedTicks = Stopwatch.GetTimestamp() - startTicks;
            double elapsedUs = elapsedTicks * 1_000_000.0 / Stopwatch.Frequency;

            return new SearchResult
            {
                AlgorithmName = "Tabla Hash (Encadenamiento)",
                Target = target,
                Found = foundIndex >= 0,
                Position = foundIndex,
                BucketIndex = bucket,
                Comparisons = comparisons,
                Iterations = iterations,
                ElapsedMicroseconds = elapsedUs
            };
        }

        /// <summary>
        /// Búsqueda sin asignaciones para mediciones precisas en lote (benchmark).
        /// </summary>
        public bool SearchRaw(int target, out long comparisons, out long iterations)
        {
            comparisons = 0;
            iterations = 0;

            int bucket = Hash(target);
            HashNode? current = _buckets[bucket];

            while (current != null)
            {
                iterations++;
                comparisons++;
                if (current.Key == target)
                {
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        /// <summary>
        /// Calcula métricas estructurales de la tabla: cubetas vacías, longitud máxima de cadena y distribución.
        /// </summary>
        public HashTableStats ComputeStats(int datasetSize, double buildTimeMs, double sortTimeMs)
        {
            int emptyBuckets = 0;
            int maxChainLength = 0;
            long totalNodesInNonEmpty = 0;
            int nonEmptyBuckets = 0;
            var distribution = new SortedDictionary<int, int>();

            for (int i = 0; i < Capacity; i++)
            {
                int chainLen = 0;
                HashNode? current = _buckets[i];
                while (current != null)
                {
                    chainLen++;
                    current = current.Next;
                }

                if (chainLen == 0)
                {
                    emptyBuckets++;
                }
                else
                {
                    nonEmptyBuckets++;
                    totalNodesInNonEmpty += chainLen;
                    if (chainLen > maxChainLength)
                    {
                        maxChainLength = chainLen;
                    }
                }

                distribution.TryGetValue(chainLen, out int existingCount);
                distribution[chainLen] = existingCount + 1;
            }

            return new HashTableStats
            {
                DatasetSize = datasetSize,
                Capacity = Capacity,
                LoadFactor = (double)Count / Capacity,
                InsertionCollisions = InsertionCollisions,
                EmptyBuckets = emptyBuckets,
                EmptyBucketsPercent = (emptyBuckets * 100.0) / Capacity,
                MaxChainLength = maxChainLength,
                AvgNonEmptyChainLength = nonEmptyBuckets > 0 ? (double)totalNodesInNonEmpty / nonEmptyBuckets : 0.0,
                BuildTimeMs = buildTimeMs,
                SortTimeMs = sortTimeMs,
                ChainLengthDistribution = distribution
            };
        }

        private static int NextPrime(int n)
        {
            if (n <= 2) return 2;
            if (n % 2 == 0) n++;

            while (!IsPrime(n))
            {
                n += 2;
            }

            return n;
        }

        private static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2 || n == 3) return true;
            if (n % 2 == 0 || n % 3 == 0) return false;

            int limit = (int)Math.Sqrt(n);
            for (int i = 5; i <= limit; i += 6)
            {
                if (n % i == 0 || n % (i + 2) == 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
