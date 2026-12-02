using AdventOfCode2026.Input;
using ConsoleHelper;

namespace AdventOfCode2026.Days
{
    public class Day1(bool debug = false) : IDay
    {
        long IDay.Day => 1;
        string IDay.Title => "Dusty Shed";

        public long GetFirstAnswer()
        {
            var input = InputSplitter.SplitIntoSingleInts(Day1ContainerIds.Input);

            return input
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Aggregate(1L, (acc, g) => acc * g.Key);
        }

        public long GetSecondAnswer()
        {
            var input = InputSplitter.SplitIntoSingleInts(Day1ContainerIds.Input);

            return input
                .GroupBy(x => x)
                .OrderBy(g => g.Count())
                .Take(3)
                .Aggregate(1L, (acc, g) => acc * g.Key);
        }
    }
}
