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

        internal long CountPerfectAlignedSquaresFromThisPosition(int maxDistance, Day3Position[,]? map, int rowCount, int colCount)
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

        internal long CountPerfectRotatedSquaresFromThisPosition(Day3Position[,] map, int rowCount, int colCount)
        {
            if (map == null || Value != Day3Value.Tree)
                return 0;

            long count = 0;

            for (int rowDistance = 1; rowDistance <= rowCount - Row - 1; rowDistance++)
            {
                for (int colDistance = 1; colDistance <= colCount - Column - 1; colDistance++)
                {
                    int topRightRow = Row + rowDistance;
                    int topRightCol = Column + colDistance;

                    int bottomRightRow = topRightRow + colDistance;
                    int bottomRightCol = topRightCol - rowDistance;

                    int bottomLeftRow = bottomRightRow - rowDistance;
                    int bottomLeftCol = bottomRightCol - colDistance;

                    if (topRightCol >= colCount || bottomLeftRow >= rowCount || bottomRightCol >= colCount || bottomRightRow >= rowCount
                        || topRightRow < 0 || bottomLeftCol < 0 || bottomRightRow < 0)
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
