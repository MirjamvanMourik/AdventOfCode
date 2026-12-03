namespace AdventOfCode2026.Extras
{
    public class Day3Position(int c, int r, string value)
    {
        public int Column { get; set; } = c;
        public int Row { get; set; } = r;
        public Day3Value Value { get; set; } = value == "." ? Day3Value.Empty : Day3Value.Tree;
        public bool IsPartOfPerfectSquare { get; set; } = false;
        public Day3Position? Up { get; set; }
        public Day3Position? Down { get; set; }
        public Day3Position? Left { get; set; }
        public Day3Position? Right { get; set; }

        public long CountPerfectAlignedSquaresFromThisPosition(int maxDistance, Day3Position[,]? map, int rowCount, int colCount)
        {
            if (map == null || Value != Day3Value.Tree)
                return 0;

            long count = 0;

            for (int distance = 1; distance <= maxDistance; distance++)
            {
                int topRightRow = Row;
                int topRightCol = Column + distance;
                int bottomLeftRow = Row + distance;
                int bottomLeftCol = Column;
                int bottomRightRow = Row + distance;
                int bottomRightCol = Column + distance;

                // Boundary checks
                if (topRightCol >= colCount || bottomLeftRow >= rowCount || bottomRightCol >= colCount || bottomRightRow >= rowCount)
                    continue;

                var topRight = map[topRightRow, topRightCol];
                var bottomLeft = map[bottomLeftRow, bottomLeftCol];
                var bottomRight = map[bottomRightRow, bottomRightCol];

                if (topRight.Value == Day3Value.Tree &&
                    bottomLeft.Value == Day3Value.Tree &&
                    bottomRight.Value == Day3Value.Tree)
                {
                    IsPartOfPerfectSquare = true;
                    topRight.IsPartOfPerfectSquare = true;
                    bottomLeft.IsPartOfPerfectSquare = true;
                    bottomRight.IsPartOfPerfectSquare = true;

                    count++;
                }
            }

            return count;
        }
    }

    public enum Day3Value
    {
        Empty,
        Tree
    }
}
