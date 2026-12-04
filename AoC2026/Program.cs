using System.Diagnostics;

namespace AoC2026
{
    class MainProgram
    {
        static void Main(string[] args)
        {
            int dayParamIndex = Array.IndexOf(args, "--day");
            string[] inputDay;
            if (dayParamIndex < 0)
            {
                if (Array.IndexOf(args, "--today") < 0)
                {
                    inputDay = string.Join(",", Enumerable.Range(1, 25)).Split(",");
                }
                else
                {
                    var today = DateTime.Today;
                    inputDay = [today.Day.ToString()];
                }
            }
            else
            {
                inputDay = args[dayParamIndex + 1].Split(',');
            }

            int inputFileIndex = Array.IndexOf(args, "--inputdir");
            string inputDir;
            if (inputFileIndex < 0)
            {
                Console.WriteLine("Which path holds the input files?");
                string? input;
                do
                {
                    input = Console.ReadLine();
                }
                while (string.IsNullOrEmpty(input));
                inputDir = input;
            }
            else
            {
                inputDir = args[inputFileIndex + 1];
            }

            int fileNameSuffix = Array.IndexOf(args, "--demo") >= 0 ? 1 : 2;

            Stopwatch clock = new();
            Stopwatch allClock = new();
            allClock.Start();

            if (inputDay.Contains("1"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("1.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day1(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("2"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("2.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day2(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("3"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("3.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day3(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }
/*
            if (inputDay.Contains("4"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("4.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day4(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("5"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("5.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day5(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("6"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("6.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day6(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("7"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("7.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day7(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("8"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("8.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day8(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("9"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("9.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day9(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("10"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("10.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day10(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("11"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("11.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day11(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("12"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("12.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day12(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("13"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("13.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day13(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("14"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("14.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day14(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }

            if (inputDay.Contains("15"))
            {
                var input = File.ReadAllLines(Path.Combine(inputDir, string.Format("15.{0}.txt", fileNameSuffix)));
                clock.Start();
                var challenge = new Day15(input);
                Console.WriteLine(challenge.ToString());
                clock.Stop();
                Console.WriteLine(Messages.Timer, challenge.GetType(), clock.ElapsedTicks);
                clock.Reset();
            }*/

            allClock.Stop();
            Console.WriteLine("Full execution took {0}ms", allClock.ElapsedMilliseconds);
        }
    }
}
