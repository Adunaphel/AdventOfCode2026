using System.IO.Pipelines;

namespace AoC2026
{
    internal partial class Day3 : Day
    {
        private readonly List<List<int>> _trees = [];

        private class Square
        {
            private readonly (int, int) _topLeft;
            private readonly int _side;

            public Square((int, int) pos1, (int, int) pos2, (int, int) pos3, (int, int) pos4)
            {
                int xTopLeft;
                int yTopLeft;
                if (pos1.Item1 == pos2.Item1)
                {
                    xTopLeft = Math.Min(pos1.Item1, pos3.Item1);
                    _side = Math.Abs(pos1.Item1 - pos3.Item1);
                }
                else
                {
                    xTopLeft = Math.Min(pos1.Item1, pos2.Item1);
                }
                if (pos1.Item2 == pos2.Item2)
                {
                    yTopLeft = Math.Min(pos1.Item2, pos3.Item2);
                }
                else
                {
                    yTopLeft = Math.Min(pos1.Item2, pos2.Item2);
                }
                _topLeft = (xTopLeft, yTopLeft);
            }

            public (int, int) TopLeftCorner
            {
                get => _topLeft;
            }

            public int Side
            {
                get => _side;
            }

            public bool Equals(Square? other)
            {
                ArgumentNullException.ThrowIfNull(other);
                return _topLeft == other.TopLeftCorner && _side == other.Side;
            }

            public override bool Equals(object? obj) => Equals(obj as Square);
        }

        public Day3(string[] input)
        {
            foreach (var line in input)
            {
                List<int> trees = [];
                int pos = 0;
                do
                {
                    pos = line.IndexOf('#', pos);
                    if (pos >= 0)
                    {
                        trees.Add(pos);
                    }
                    pos++;
                } while (pos > 0);
                _trees.Add(trees);
            }
        }

        public override double Challenge1()
        {
            int result = 0;

            for (int l = 0; l < _trees.Count; l++)
            {
                for (int i = 0; i < _trees[l].Count; i++)
                {
                    for (int j = i + 1; j < _trees[l].Count; j++)
                    {
                        int diff = _trees[l][j] - _trees[l][i];
                        if (l + diff < _trees.Count)
                        {
                            if (_trees[l + diff].Contains(_trees[l][i]) && _trees[l + diff].Contains(_trees[l][j]))
                            {
                                result++;
                            }
                        }
                    }
                }
            }
            return result;
        }
    }
}
