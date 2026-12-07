using System.Diagnostics;
using Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Models;

namespace Tarea_6._2_Implementación_y_evaluación_de_búsquedas.Algorithms
{
    public static class SearchAlgorithms
    {
        public static SearchResult SequentialSearch(int[] data, int target)
        {
            long comparisons = 0;
            long iterations = 0;
            long startTicks = Stopwatch.GetTimestamp();

            int foundIndex = -1;
            for (int i = 0; i < data.Length; i++)
            {
                iterations++;
                comparisons++;
                if (data[i] == target)
                {
                    foundIndex = i;
                    break;
                }
            }

            long elapsedTicks = Stopwatch.GetTimestamp() - startTicks;
            double elapsedUs = elapsedTicks * 1_000_000.0 / Stopwatch.Frequency;

            return new SearchResult
            {
                AlgorithmName = "Búsqueda Secuencial",
                Target = target,
                Found = foundIndex >= 0,
                Position = foundIndex,
                Comparisons = comparisons,
                Iterations = iterations,
                ElapsedMicroseconds = elapsedUs
            };
        }

        public static bool SequentialSearchRaw(int[] data, int target, out long comparisons, out long iterations)
        {
            comparisons = 0;
            iterations = 0;

            for (int i = 0; i < data.Length; i++)
            {
                iterations++;
                comparisons++;
                if (data[i] == target)
                {
                    return true;
                }
            }

            return false;
        }

        public static SearchResult BinarySearch(int[] sortedData, int target)
        {
            long comparisons = 0;
            long iterations = 0;
            long startTicks = Stopwatch.GetTimestamp();

            int low = 0;
            int high = sortedData.Length - 1;
            int foundIndex = -1;

            while (low <= high)
            {
                iterations++;
                int mid = low + ((high - low) >> 1);
                int midValue = sortedData[mid];

                comparisons++;
                if (midValue == target)
                {
                    foundIndex = mid;
                    break;
                }

                comparisons++;
                if (midValue < target)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            long elapsedTicks = Stopwatch.GetTimestamp() - startTicks;
            double elapsedUs = elapsedTicks * 1_000_000.0 / Stopwatch.Frequency;

            return new SearchResult
            {
                AlgorithmName = "Búsqueda Binaria",
                Target = target,
                Found = foundIndex >= 0,
                Position = foundIndex,
                Comparisons = comparisons,
                Iterations = iterations,
                ElapsedMicroseconds = elapsedUs
            };
        }

        public static bool BinarySearchRaw(int[] sortedData, int target, out long comparisons, out long iterations)
        {
            comparisons = 0;
            iterations = 0;

            int low = 0;
            int high = sortedData.Length - 1;

            while (low <= high)
            {
                iterations++;
                int mid = low + ((high - low) >> 1);
                int midValue = sortedData[mid];

                comparisons++;
                if (midValue == target)
                {
                    return true;
                }

                comparisons++;
                if (midValue < target)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return false;
        }
    }
}
