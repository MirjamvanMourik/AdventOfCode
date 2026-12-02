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

        public long GetFirstAnswer()
        {
            return CalculateDistance(Day2Program.Input);
        }

        public long GetSecondAnswer()
        {
            var input = Day2Program.Input;
            var currentIndex = 0;
            var debug = false;

            if (debug)
            {
                Console.WriteLine($"Original Program: {input}");
            }

            if (input[0] != Pattern[0])
            {
                foreach (var p in Pattern)
                {
                    var index = input.IndexOf(p);
                    if (index >= 0)
                    {
                        input = input.Remove(index, 1).Insert(currentIndex, p.ToString());
                        break;
                    }
                }
            }
            
            foreach (char _ in input)
            {
                var subInput = input[(currentIndex + 1)..];
                var currentPatternIndex = Pattern.IndexOf(input[currentIndex]);
                var farthestChar = Pattern[0];
                var farthestIndex = 0;
                var farthestDistance = 0;

                foreach (var p in Pattern)
                {
                    if (subInput.Contains(p))
                    {
                        var distance = CalculateDistanceByIndex(Pattern.IndexOf(p), currentPatternIndex);

                        if (distance > farthestDistance)
                        {
                            farthestDistance = distance;
                            farthestChar = p;
                            farthestIndex = subInput.IndexOf(p) + currentIndex + 1;
                        }
                    }
                }

                if (subInput.Contains(farthestChar))
                {
                    input = input.Remove(farthestIndex, 1).Insert(currentIndex + 1, farthestChar.ToString());
                }

                currentIndex++;
            }

            if (debug)
            {
                Console.WriteLine($"New Program: {input}");
            }

            return CalculateDistance(input, debug);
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
                var currentIndex = Pattern.IndexOf(c);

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