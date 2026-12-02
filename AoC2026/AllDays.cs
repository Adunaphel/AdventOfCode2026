namespace AoC2026
{
    internal class AllDays
    {
        internal static IEnumerable<int> GetIndices(string haystack, char needle, int start = 0)
        {
            start = haystack.IndexOf(needle, start);
            while (start != -1)
            {
                yield return start;
                start = haystack.IndexOf(needle, start + 1);
            }
        }

        internal static List<(int, int)> GetNeighbors(List<string> grid, int x, int y)
        {
            int height = grid.Count;
            int width = grid[0].Length;
            List<(int, int)> output = [];
            if (y != 0 && x != 0)
            {
                output.Add((x - 1, y - 1));
            }
            if (y != 0)
            {
                output.Add((x, y - 1));
            }
            if (y != 0 && x < width - 1)
            {
                output.Add((x + 1, y - 1));
            }
            if (x != 0)
            {
                output.Add((x - 1, y));
            }
            if (x < width - 1)
            {
                output.Add((x + 1, y));
            }
            if (y < height - 1 && x != 0)
            {
                output.Add((x - 1, y + 1));
            }
            if (y < height - 1)
            {
                output.Add((x, y + 1));
            }
            if (y < height - 1 && x < width - 1)
            {
                output.Add((x + 1, y + 1));
            }
            return output;
        }
    }
}
