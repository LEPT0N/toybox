using System;
using System.Collections.Generic;
using advent_of_code_common.input_reader;

namespace advent_of_code_2026.days
{
    internal class day_02
    {
        internal static int step_forwards_once(
            string path,
            int current_index)
        {
            return (current_index + 1) % path.Length;
        }

        internal static int step_backwards_once(
            string path,
            int current_index)
        {
            return current_index == 0 ? path.Length - 1 : current_index - 1;
        }

        internal static int count_steps(
            string path,
            int start_index,
            int end_index)
        {
            int distance = 0;
            int index = start_index;

            // Always step at least once in case we're starting and stopping on the same index.
            do
            {
                index = step_forwards_once(path, index);
                distance++;
            } while (index != end_index);

            return distance;
        }

        internal static string parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            return input_reader.read_line();
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            string input = parse_input(input_reader, pretty);

            string path = "roygbv";
            int current_index = 0;
            int total_distance = 0;

            // Process each letter in the input.
            foreach (char destination in input)
            {
                int distance = 0;

                // For each letter, step forwards until we find that letter.
                do
                {
                    current_index = step_forwards_once(path, current_index);
                    distance++;
                } while (path[current_index] != destination);

                // Note how far that took us.

                total_distance += distance;

                if (pretty)
                {
                    Console.WriteLine($"Stepped {distance} to land on {destination} for a total distance of {total_distance}");
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {total_distance}");
            Console.ResetColor();
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            string input = parse_input(input_reader, pretty);

            // Count up how many times each color shows up in the input.
            Dictionary<char, int> bucketed_input = [];
            bucketed_input['r'] = 0;
            bucketed_input['o'] = 0;
            bucketed_input['y'] = 0;
            bucketed_input['g'] = 0;
            bucketed_input['b'] = 0;
            bucketed_input['v'] = 0;

            foreach (char destination in input)
            {
                bucketed_input[destination]++;
            }

            string path = "roygbv";
            int total_distance = 0;

            // This assume I have at least one 'r' in the input.
            // I could fix this by searching [rvbgoy] to see what we find first, but I don't care!
            int start_index = 0;
            int current_index = 0;
            int new_index = 0;

            do
            {
                // Count how far it takes to step to our new index.
                int distance = count_steps(path, current_index, new_index);
                total_distance += distance;
                current_index = new_index;

                if (pretty)
                {
                    Console.WriteLine($"Stepped {distance} to land on the first '{path[new_index]}' for a total distance of {total_distance}");
                }

                // jump through all the current characters.
                // Ignore one since we used that input to get here.
                int remainder_in_bucket = bucketed_input[path[current_index]] - 1;
                distance = remainder_in_bucket * path.Length;
                total_distance += distance;

                if (pretty)
                {
                    Console.WriteLine($"Stepped {distance} to land on the remaining {remainder_in_bucket} '{path[new_index]}'s for a total distance of {total_distance}");
                }

                // Find the next letter that exists in the input
                do
                {
                    new_index = step_backwards_once(path, new_index);
                } while (bucketed_input[path[new_index]] == 0);

            // Stop looping when we end up at the color we started with.
            } while (start_index != new_index);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {total_distance}");
            Console.ResetColor();
        }
    }
}
