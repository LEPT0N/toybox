using advent_of_code_common.input_reader;
using advent_of_code_common.int_math;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace advent_of_code_2026.days
{
    internal partial class day_07
    {
        internal abstract class i_item_location(string n)
        {
            public readonly string name = n;

            public c_vector get_location()
            {
                List<string> parents = [];

                return get_location_internal(parents);
            }

            public abstract c_vector get_location_internal(List<string> parents);

            public virtual void consider_other(i_item_location other) { }
        }

        [DebuggerDisplay("{name} is at {location.x},{location.y}", Type = "c_type")]
        internal partial class c_absolute_item_location(string n, int x, int y) : i_item_location(n)
        {
            private readonly c_vector location = new c_vector(x, y);

            public override c_vector get_location_internal(List<string> parents)
            {
                return location;
            }

            [GeneratedRegex(@"^(\w+) is at (\d+),(\d+)$")]
            private static partial Regex k_input_pattern { get; }

            public static bool try_create(string input, out i_item_location result)
            {
                Match match = k_input_pattern.Match(input);

                if (!match.Success)
                {
                    result = null;
                    return false;
                }

                result = new c_absolute_item_location(
                    match.Groups[1].Value,
                    int.Parse(match.Groups[2].Value),
                    int.Parse(match.Groups[3].Value));
                return true;
            }
        }

        [DebuggerDisplay("{name} is {offset.x},{offset.y} from {source_name}", Type = "c_offset_item_location")]
        internal partial class c_offset_item_location(string n, int x, int y, string o) : i_item_location(n)
        {
            private readonly c_vector offset = new c_vector(x, y);
            private readonly string source_name = o;

            private List<i_item_location> sources = [];

            public override c_vector get_location_internal(List<string> parents)
            {
                if (parents.Contains(name))
                {
                    return null;
                }

                parents.Add(name);

                List<c_vector> source_locations = sources
                    .Select(s =>
                    {
                        return s.get_location_internal(parents);
                    })
                    .Where(l => l != null)
                    .ToList();

                parents.RemoveAt(parents.Count - 1);

                if (source_locations.Count() == 0)
                {
                    return null;
                }

                if (source_locations.Count() != 1)
                {
                    throw new Exception("unexpected number of source locations.");
                }

                return source_locations.First().add(offset);
            }

            public override void consider_other(i_item_location other)
            {
                if (other.name == source_name)
                {
                    sources.Add(other);
                }
            }

            [GeneratedRegex(@"^(\w+) is \+?(-?\d+),\+?(-?\d+) from (\w+)$")]
            private static partial Regex k_input_pattern { get; }

            public static bool try_create(string input, out List<i_item_location> result)
            {
                result = [];

                Match match = k_input_pattern.Match(input);

                if (!match.Success)
                {
                    return false;
                }

                result.Add(new c_offset_item_location(
                    match.Groups[1].Value,
                    int.Parse(match.Groups[2].Value),
                    int.Parse(match.Groups[3].Value),
                    match.Groups[4].Value));

                result.Add(new c_offset_item_location(
                    match.Groups[4].Value,
                    -int.Parse(match.Groups[2].Value),
                    -int.Parse(match.Groups[3].Value),
                    match.Groups[1].Value));

                return true;
            }
        }

        [DebuggerDisplay("{name} is between {first_name} and {second_name}", Type = "c_between_item_location")]
        internal partial class c_between_item_location(string n, string f, string s) : i_item_location(n)
        {
            private readonly string first_name =  f;
            private readonly string second_name = s;
            private List<i_item_location> firsts = [];
            private List<i_item_location> seconds = [];

            public override c_vector get_location_internal(List<string> parents)
            {
                if (parents.Contains(name))
                {
                    return null;
                }

                parents.Add(name);

                List<c_vector> first_locations = firsts
                    .Select(s => s.get_location_internal(parents))
                    .Where(l => l != null)
                    .ToList();

                List<c_vector> second_locations = seconds
                    .Select(s => s.get_location_internal(parents))
                    .Where(l => l != null)
                    .ToList();

                parents.RemoveAt(parents.Count - 1);

                if (first_locations.Count() == 0 || second_locations.Count() == 0)
                {
                    return null;
                }

                if (first_locations.Count() != 1 || second_locations.Count() != 1)
                {
                    throw new Exception("unexpected number of source locations.");
                }

                return first_locations.First().add(second_locations.First()).divide(2);
            }

            public override void consider_other(i_item_location other)
            {
                if (other.name == first_name)
                {
                    firsts.Add(other);
                }

                if (other.name == second_name)
                {
                    seconds.Add(other);
                }
            }

            [GeneratedRegex(@"^(\w+) is between (\w+) and (\w+)$")]
            private static partial Regex k_input_pattern { get; }

            public static bool try_create(string input, out List<i_item_location> result)
            {
                result = [];

                Match match = k_input_pattern.Match(input);

                if (!match.Success)
                {
                    return false;
                }

                // 2 <-> 1 <-> 3

                result.Add(new c_between_item_location(
                    match.Groups[1].Value,
                    match.Groups[2].Value,
                    match.Groups[3].Value));

                result.Add(new c_next_to_item_location(
                    match.Groups[2].Value,
                    match.Groups[1].Value,
                    match.Groups[3].Value));

                result.Add(new c_next_to_item_location(
                    match.Groups[3].Value,
                    match.Groups[1].Value,
                    match.Groups[2].Value));

                return true;
            }
        }

        [DebuggerDisplay("{name} is next to {close_name} and {far_name}", Type = "c_next_to_item_location")]
        internal class c_next_to_item_location(string n, string c, string f) : i_item_location(n)
        {
            private readonly string close_name = c;
            private readonly string far_name = f;
            private List<i_item_location> closes = [];
            private List<i_item_location> fars = [];

            public override c_vector get_location_internal(List<string> parents)
            {
                if (parents.Contains(name))
                {
                    return null;
                }

                parents.Add(name);

                List<c_vector> close_locations = closes
                    .Select(s => s.get_location_internal(parents))
                    .Where(l => l != null)
                    .ToList();

                List<c_vector> far_locations = fars
                    .Select(s => s.get_location_internal(parents))
                    .Where(l => l != null)
                    .ToList();

                parents.RemoveAt(parents.Count - 1);

                if (close_locations.Count() == 0 || far_locations.Count() == 0)
                {
                    return null;
                }

                if (close_locations.Count() != 1 || far_locations.Count() != 1)
                {
                    throw new Exception("unexpected number of source locations.");
                }

               return close_locations.First().subtract(far_locations.First()).add(close_locations.First());
            }

            public override void consider_other(i_item_location other)
            {
                if (other.name == close_name)
                {
                    closes.Add(other);
                }

                if (other.name == far_name)
                {
                    fars.Add(other);
                }
            }
        }

        internal static i_item_location[] parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            List<i_item_location> item_locations = [];

            while (input_reader.has_more_lines())
            {
                string line = input_reader.read_line();

                if (c_absolute_item_location.try_create(line, out i_item_location absolute_item_location))
                {
                    item_locations.Add(absolute_item_location);
                }
                else if (c_between_item_location.try_create(line, out List<i_item_location> between_item_location))
                {
                    item_locations.AddRange(between_item_location);
                }
                else if (c_offset_item_location.try_create(line, out List<i_item_location> offset_item_location))
                {
                    item_locations.AddRange(offset_item_location);
                }
                else
                {
                    throw new Exception($"Unable to parse line \"{line}\"");
                }
            }

            foreach (i_item_location known_item_location in item_locations)
            {

                foreach (i_item_location item_location in item_locations)
                {
                    item_location.consider_other(known_item_location);
                }
            }

            return item_locations.ToArray();
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            i_item_location[] item_locations = parse_input(input_reader, pretty);

            i_item_location shovel_location = item_locations.Where(l => l.name == "SHOVEL").First();

            c_vector result = shovel_location.get_location();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result.x},{result.y}");
            Console.ResetColor();
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            i_item_location[] item_locations = parse_input(input_reader, pretty);

            i_item_location shovel_location = item_locations.Where(l => l.name == "X").First();

            c_vector result = shovel_location.get_location();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result.x},{result.y}");
            Console.ResetColor();
        }
    }
}
