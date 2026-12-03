using System.Text;

namespace AdventOfCode2026.Extras
{
    public class Day3Map
    {
        public Day3Position[,]? Map { get; set; }
        private int RowCount = 0;
        private int ColCount = 0;

        public long FindPerfectAlignedSquares(List<List<string>> input, bool printMap = false, bool includeRotatedSquares = false)
        {
            long amountOfPerfectSquares = 0;

            if (Map == null)
            {
                CreateGrid(input);
            }

            for (int r = 0; r < RowCount; r++)
            {
                for (int c = 0; c < ColCount; c++)
                {
                    var pos = Map![r, c];

                    if (pos.Value == Day3Value.Empty)
                        continue;

                    var distance = Math.Min(RowCount - r - 1, ColCount - c - 1);
                    amountOfPerfectSquares += pos.CountPerfectAlignedSquaresFromThisPosition(distance, Map, RowCount, ColCount);

                    if (includeRotatedSquares)
                    {
                        amountOfPerfectSquares += pos.CountPerfectRotatedSquaresFromThisPosition(Map, RowCount, ColCount);
                    }
                }
            }

            if (printMap)
            {
                PrintGrid();
            }

            return amountOfPerfectSquares;
        }

        public void CreateGrid(List<List<string>> input)
        {
            RowCount = input.Count;
            ColCount = input[0].Count;

            Map = new Day3Position[RowCount, ColCount];

            for (int r = 0; r < RowCount; r++)
            {
                for (int c = 0; c < ColCount; c++)
                {
                    Map[r, c] = new Day3Position(c, r, input[r][c]);
                }
            }

            foreach (var pos in Map)
            {
                int r = pos.Row;
                int c = pos.Column;

                pos.Up ??= r > 0 ? Map[r - 1, c] : null;
                pos.Down ??= r < RowCount - 1 ? Map[r + 1, c] : null;
                pos.Left ??= c > 0 ? Map[r, c - 1] : null;
                pos.Right ??= c < ColCount - 1 ? Map[r, c + 1] : null;
            }
        }

        private void PrintGrid()
        {
            if (Map == null)
                return;

            for (int r = 0; r < RowCount; r++)
            {
                var sb = new StringBuilder();

                for (int c = 0; c < ColCount; c++)
                {
                    var pos = Map[r, c];

                    if (pos != null)
                    {
                        string valStr = pos.Value.ToString() ?? string.Empty;
                        var consoleColor = pos.Value == Day3Value.Tree && pos.IsPartOfPerfectSquare ? ConsoleColor.Green : ConsoleColor.White;

                        if (string.Equals(valStr, "Empty", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.ForegroundColor = consoleColor;
                            Console.Write(". ");
                        }
                        else if (string.Equals(valStr, "Tree", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.ForegroundColor = consoleColor;
                            Console.Write("# ");
                        }
                        else if (!string.IsNullOrEmpty(valStr))
                        {
                            Console.ForegroundColor = consoleColor;
                            Console.Write(valStr[0]);
                        }
                        else
                        {
                            Console.Write("  ");
                            Console.ResetColor();
                        }
                    }
                }

                Console.WriteLine();
            }
        }
    }
}