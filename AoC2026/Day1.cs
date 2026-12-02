namespace AoC2026
{
    internal partial class Day1(string[] input) : Day
    {
        private readonly List<Occurrence> _common = [.. Array.ConvertAll(input, int.Parse).GroupBy(id => id).Select(x => new Occurrence(x.Key, x.Count())).OrderBy(x => x.Count)];
        private class Occurrence
        {
            private readonly int _number;
            private readonly int _count;

            public Occurrence(int Number, int Count)
            {
                _count = Count;
                _number = Number;
            }

            public Occurrence(int Number)
            {
                _count = 0;
                _number = Number;
            }

            public int Count => _count;
            public int Number => _number;
            public double ToDouble() => _number;

            public static implicit operator Occurrence(int x) => new(x);
            public static implicit operator int(Occurrence x) => x.Number;
            public static implicit operator double(Occurrence x) => x.Number;
        }

        public override double Challenge1() => _common.TakeLast(3).Aggregate((a, b) => a * b);
        public override double Challenge2() => _common.Take(3).Aggregate((a, b) => a * b);
    }
}
