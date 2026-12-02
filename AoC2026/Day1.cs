namespace AoC2026
{
    internal partial class Day1(string[] input) : Day
    {
        private readonly List<Occurrence> _common = [.. Array.ConvertAll(input, int.Parse).GroupBy(id => id).Select(x => new Occurrence(x.Key, x.Count())).OrderBy(x => x.Count)];
        private class Occurrence (int Number, int Count)
        {
            private readonly int _number = Number;
            private readonly int _count = Count;

            public int Count => _count;
            public int Number => _number;
            public int ToInt() => _number;
        }

        public override double Challenge1() => Convert.ToDouble(_common.TakeLast(3).Aggregate((a, b) => new Occurrence(a.Number * b.Number, 0)).ToInt());
        public override double Challenge2()=> Convert.ToDouble(_common.Take(3).Aggregate((a, b) => new Occurrence(a.Number * b.Number, 0)).ToInt());
    }
}
