using AdventOfCode2026.Input;
using ConsoleHelper;
using Microsoft.Extensions.Primitives;
using System.Diagnostics;

namespace AdventOfCode2026.Days
{
    public class Day2 : IDay
    {
        long IDay.Day => 2;
        string IDay.Title => "Fulminating Farmland";
        readonly string Pattern = "roygbv";
        readonly int PatternLength = 6; // Cache pattern length
        readonly Dictionary<char, int> PatternIndexCache = new(); // Cache pattern indices

        public Day2()
        {
            // Pre-cache pattern indices for O(1) lookups
            for (int i = 0; i < Pattern.Length; i++)
            {
                PatternIndexCache[Pattern[i]] = i;
            }
        }

        public long GetFirstAnswer()
        {
            return CalculateDistance(Day2Program.Input);
        }

        public long GetSecondAnswer()
        {
            var input = new List<char>(Day2Program.Input);
            var currentIndex = 0;
            var debug = true;

            if (debug)
            {
                Console.WriteLine($"Original Program: {string.Concat(input)}");
            }

            if (input[0] != Pattern[0])
            {
                foreach (var p in Pattern)
                {
                    var index = input.IndexOf(p);
                    if (index >= 0)
                    {
                        input.RemoveAt(index);
                        input.Insert(currentIndex, p);
                        break;
                    }
                }
            }

            for (int i = 0; i < input.Count; i++)
            {
                currentIndex = i;
                var currentPatternIndex = PatternIndexCache[input[currentIndex]];
                var farthestChar = Pattern[0];
                var farthestIndex = -1;
                var farthestDistance = 0;

                // Look for farthest character in remaining input
                for (int j = currentIndex + 1; j < input.Count; j++)
                {
                    var p = input[j];
                    var distance = CalculateDistanceByIndex(PatternIndexCache[p], currentPatternIndex);

                    if (distance > farthestDistance)
                    {
                        farthestDistance = distance;
                        farthestChar = p;
                        farthestIndex = j;
                    }
                }

                // Move farthest character to next position if found
                if (farthestIndex > currentIndex)
                {
                    var charToMove = input[farthestIndex];
                    input.RemoveAt(farthestIndex);
                    input.Insert(currentIndex + 1, charToMove);
                }
            }

            if (debug)
            {
                Console.WriteLine($"New Program: {string.Concat(input)}");
            }

            return CalculateDistance(string.Concat(input), true);
        }

        private long CalculateDistance(string input, bool debug = false)
        {
            int lastIndex = 0;
            var totalDistance = 0L;

            if (debug)
            {
                Console.WriteLine($"Pattern: {Pattern}");
                Console.WriteLine($"Program: {input}");
            }

            foreach (char c in input)
            {
                var currentIndex = PatternIndexCache[c];

                var distance = CalculateDistanceByIndex(currentIndex, lastIndex);

                if (debug)
                {
                    Console.WriteLine($"Current: {c} | CurrentIndex: {currentIndex} | LastIndex: {lastIndex} | Distance: {distance}");
                }

                totalDistance += distance;

                lastIndex = currentIndex;
            }

            return totalDistance;
        }

        private int CalculateDistanceByIndex(int currentIndex, int lastIndex)
        {
            if (currentIndex == lastIndex)
            {
                return Pattern.Length;
            }
            else
            {
                if (currentIndex > lastIndex)
                {
                    return currentIndex - lastIndex;
                }
                else
                {
                    return ((Pattern.Length - 1) - lastIndex) + currentIndex + 1;
                }
            }
        }
    }
}