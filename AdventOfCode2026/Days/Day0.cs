using AdventOfCode2026.Input;
using ConsoleHelper;

namespace AdventOfCode2026.Days
{
    public class Day0(bool debug = false) : IDay
    {
        long IDay.Day => 0;
        string IDay.Title => "Base";

        public long GetFirstAnswer()
        {
            var input = InputSplitter.SplitLinesToInt(Day0Base.Example);

            var total = 0L;

            return 0;
        }

        public long GetSecondAnswer()
        {
            var input = InputSplitter.SplitLinesToInt(Day0Base.Input);

            var total = 0L;

            return 0;
        }
    }
}