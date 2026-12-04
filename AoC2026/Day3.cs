using System.IO.Pipelines;

namespace AoC2026
{
    internal partial class Day3 : Day
    {
        private readonly List<List<int>> _trees = [];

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
