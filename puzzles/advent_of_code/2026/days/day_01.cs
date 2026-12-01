using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using advent_of_code_common.input_reader;

namespace advent_of_code_2026.days
{
    internal class day_01
    {
        internal static int[] parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            List<int> input = [];

            while (input_reader.has_more_lines())
            {
                input.Add(int.Parse(input_reader.read_line()));
            }

            return input.ToArray();
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            int[] input = parse_input(input_reader, pretty);

            var top_three = input
                .GroupBy(x => x)
                .OrderByDescending(x => x.Count())
                .Take(3)
                .Select(x => x.Key)
                .ToArray();

            int result = top_three.Aggregate(1, (product, x) => product * x);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            int[] input = parse_input(input_reader, pretty);

            var top_three = input
                .GroupBy(x => x)
                .OrderBy(x => x.Count())
                .Take(3)
                .Select(x => x.Key)
                .ToArray();

            int result = top_three.Aggregate(1, (x, y) => x * y);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }
    }
}
