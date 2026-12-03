using AdventOfCode2026.Extras;
using AdventOfCode2026.Input;
using ConsoleHelper;

namespace AdventOfCode2026.Days
{
    public class Day3(bool debug = false) : IDay
    {
        long IDay.Day => 2;
        string IDay.Title => "Foggy Forest";

        public long GetFirstAnswer()
        {
            var input = InputSplitter.SplitLinesToString(Day3TreeMap.Input);

            var grid = new Day3Map();
            return grid.FindPerfectAlignedSquares(input);
        }

        public long GetSecondAnswer()
        {
            var input = InputSplitter.SplitLinesToString(Day3TreeMap.Input);

            var grid = new Day3Map();
            return grid.FindPerfectAlignedSquares(input, false, true);
        }
    }
}