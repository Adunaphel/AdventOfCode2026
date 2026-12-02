namespace AoC2026
{
    internal partial class Day1(string[] input) : Day
    {
        private readonly List<(int Key, int Count)> _common = [.. Array.ConvertAll(input, int.Parse).GroupBy(id => id).Select(x => (x.Key, x.Count())).OrderBy(x => x.Item2)];

        public override double Challenge1()
        {
            int result = 1;
            foreach (var (Key, Count) in _common.TakeLast(3))
            {
                result *= Key;
            }
            return result;
        }
        public override double Challenge2()
        {
            int result = 1;
            foreach (var (Key, Count) in _common.Take(3))
            {
                result *= Key;
            }
            return result;
        }
    }
}
