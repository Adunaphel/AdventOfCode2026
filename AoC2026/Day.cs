namespace AoC2026
{
    internal partial class Day
    {
        public virtual double Challenge1() => 0;
        public virtual double Challenge2() => 0;
        public override string ToString() => string.Format(Messages.Result, GetType(), Challenge1(), Challenge2());
    }
}
