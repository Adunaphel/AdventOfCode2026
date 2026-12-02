namespace AoC2026
{
    internal partial class Day2(string[] input) : Day
    {
        private readonly string _order = "roygbv";
        private readonly List<char> _instructions = [.. input[0].ToCharArray()];

        private int CalculateDistance(List<char> Instructions)
        {
            int result = 0;
            char location = 'r';

            foreach (var step in Instructions)
            {
                int stepLength = _order.IndexOf(step) - _order.IndexOf(location);
                if (stepLength <= 0)
                {
                    stepLength += _order.Length;
                }
                result += stepLength;
                location = step;
            }

            return result;
        }

        private class SortColours : Comparer<char>
        {
            private readonly string _sortOrder = "rvbgyo";
            public override int Compare(char a, char b) => _sortOrder.IndexOf(a) - _sortOrder.IndexOf(b);
        }

        public override double Challenge1() => CalculateDistance(_instructions);

        public override double Challenge2()
        {
            List<char> instructions = [.._instructions];
            instructions.Sort(new SortColours());
            return CalculateDistance(instructions);
        }
    }
}
