using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using advent_of_code_common.display_helpers;
using advent_of_code_common.extensions;
using advent_of_code_common.input_reader;
using advent_of_code_common.int_math;

namespace advent_of_code_2026.days
{
    internal class day_06
    {
        [DebuggerDisplay("[{value}] -> placed = {placed} neighbor count = {neighbor_count}", Type = "c_type")]
        internal class c_light(int v)
        {
            public readonly int value = v;
            public bool placed = false;

            private HashSet<c_light> neighbors = new HashSet<c_light>(new c_light_comparer());

            public int neighbor_count {  get { return neighbors.Count; } }

            public static void link(c_light a, c_light b)
            {
                a.neighbors.Add(b);
                b.neighbors.Add(a);
            }

            // Find any unplaced neighbor to this light.
            public c_light get_unplaced_neighbor()
            {
                return neighbors.Where(n => !n.placed).FirstOrDefault();
            }

            // Find any unplaced neighbor to this light that has N neighbors.
            public c_light get_unplaced_neighbor(int neighbor_count)
            {
                return neighbors.Where(n => n.neighbors.Count == neighbor_count && !n.placed).FirstOrDefault();
            }
        }

        internal class c_light_comparer : IEqualityComparer<c_light>
        {
            public bool Equals(c_light a, c_light b)
            {
                return a.value == b.value;
            }

            public int GetHashCode(c_light a)
            {
                return a.value;
            }
        }

        internal static c_light[] parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            Dictionary<int, c_light> lights = [];

            while (input_reader.has_more_lines())
            {
                string[] line = input_reader.read_line().Split('-');

                int first_value = int.Parse(line[0]);

                c_light first_light = lights.get_or_create(first_value, key => new c_light(key));

                foreach(int second_value in line[1].Split(',').Select(x => int.Parse(x)))
                {
                    c_light second_light = lights.get_or_create(second_value, key => new c_light(key));

                    c_light.link(first_light, second_light);
                }
            }

            return lights.Values.ToArray();
        }

        internal static c_light[][] untangle_lights(
            c_light[] lights)
        {
            List<c_light[]> untangled_lights = [];

            // Untangle the first row

            List<c_light> light_row = [];

            {
                // Find any light with two neighbors. That's our first corner.
                c_light first_corner = lights.Where(l => l.neighbor_count == 2).FirstOrDefault();
                first_corner.placed = true;
                light_row.Add(first_corner);

                // Continue down neighbors that have 3 neighbors each.
                c_light current_light = first_corner;
                while(true)
                {
                    c_light next_light = current_light.get_unplaced_neighbor(3);
                    if (next_light == null) { break; }
                    current_light = next_light;

                    current_light.placed = true;
                    light_row.Add(current_light);
                }

                // The next corner along this row has two neighbors.
                c_light second_corner = current_light.get_unplaced_neighbor(2);
                second_corner.placed = true;
                light_row.Add(second_corner);

                untangled_lights.Add(light_row.ToArray());
            }

            // Untangle each interior row

            while (light_row[0].get_unplaced_neighbor() != null)
            {
                List<c_light> next_light_row = [];

                // The next row is just the unplaced neighbors of the previous row.
                // Since we place them as we go, there's always one unplaced neighbor each time.
                foreach (c_light light in light_row)
                {
                    c_light next_light = light.get_unplaced_neighbor();
                    next_light.placed = true;
                    next_light_row.Add(next_light);
                }

                untangled_lights.Add(next_light_row.ToArray());

                light_row = next_light_row;
            }

            return untangled_lights.ToArray();
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            c_light[] lights = parse_input(input_reader, pretty);

            c_light[][] untangled_lights = untangle_lights(lights);

            c_light center_light = untangled_lights[untangled_lights.Length / 2][untangled_lights[0].Length / 2];

            if (pretty)
            {
                untangled_lights.display(light =>
                {
                    if (light == center_light)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }

                    Console.Write($" {light.value.ToString(),4} ");
                    Console.ResetColor();
                }, 6);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {center_light.value}");
            Console.ResetColor();
        }

        // Search through the array to find the indicies of the target light.
        internal static c_vector get_position(
            c_light[][] untangled_lights,
            int target_value)
        {
            for (int row = 0; row < untangled_lights.Length; row++)
            {
                for (int col = 0; col < untangled_lights[row].Length; col++)
                {
                    if (untangled_lights[row][col].value == target_value)
                    {
                        return new c_vector(row, col);
                    }
                }
            }

            throw new Exception($"Light {target_value} wasn't found.");
        }

        // Check if the given lights are at the expected offsets from each other.
        internal static bool is_properly_oriented(
            c_light[][] untangled_lights,
            c_vector offset_2_from_1,
            c_vector offset_3_from_1)
        {
            c_vector position_1 = get_position(untangled_lights, 1);
            c_vector position_2 = get_position(untangled_lights, 2);
            c_vector position_3 = get_position(untangled_lights, 3);

            return offset_2_from_1.equal_to(position_2.subtract(position_1))
                && offset_3_from_1.equal_to(position_3.subtract(position_1));
        }

        // Try to flip and rotate the lights to see if any are at the proper orientation.
        internal static c_light[][] try_align_lights(
            c_light[][] untangled_lights,
            c_vector offset_2_from_1,
            c_vector offset_3_from_1,
            bool pretty,
            Action<c_light> display_action)
        {
            if (pretty) { untangled_lights.display(display_action, 6); }
            if (is_properly_oriented(untangled_lights, offset_2_from_1, offset_3_from_1)) return untangled_lights;

            untangled_lights = untangled_lights.rotate();
            if (pretty) { untangled_lights.display(display_action, 6); }
            if (is_properly_oriented(untangled_lights, offset_2_from_1, offset_3_from_1)) return untangled_lights;

            untangled_lights = untangled_lights.rotate();
            if (pretty) { untangled_lights.display(display_action, 6); }
            if (is_properly_oriented(untangled_lights, offset_2_from_1, offset_3_from_1)) return untangled_lights;

            untangled_lights = untangled_lights.rotate();
            if (pretty) { untangled_lights.display(display_action, 6); }
            if (is_properly_oriented(untangled_lights, offset_2_from_1, offset_3_from_1)) return untangled_lights;

            untangled_lights = untangled_lights.flip();
            if (pretty) { untangled_lights.display(display_action, 6); }
            if (is_properly_oriented(untangled_lights, offset_2_from_1, offset_3_from_1)) return untangled_lights;

            untangled_lights = untangled_lights.rotate();
            if (pretty) { untangled_lights.display(display_action, 6); }
            if (is_properly_oriented(untangled_lights, offset_2_from_1, offset_3_from_1)) return untangled_lights;

            untangled_lights = untangled_lights.rotate();
            if (pretty) { untangled_lights.display(display_action, 6); }
            if (is_properly_oriented(untangled_lights, offset_2_from_1, offset_3_from_1)) return untangled_lights;

            untangled_lights = untangled_lights.rotate();
            if (pretty) { untangled_lights.display(display_action, 6); }
            if (is_properly_oriented(untangled_lights, offset_2_from_1, offset_3_from_1)) return untangled_lights;

            return null;
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            Action<c_light> display_action = null;
            if (pretty)
            {
                display_action = light =>
                {
                    if (light.value == 1 || light.value == 2 || light.value == 3)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else if (light.value == 2026)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }

                    Console.Write($" {light.value.ToString(),4} ");
                    Console.ResetColor();
                };
            }

            // First untangle our lights.

            c_light[] lights = parse_input(input_reader, pretty);
            c_light[][] untangled_lights = untangle_lights(lights);

            // Then align our lights.

            c_vector light_1_coordinates = new c_vector(47, 30);
            c_vector light_2_coordinates = new c_vector(29, 59);
            c_vector light_3_coordinates = new c_vector(56, 35);

            c_vector offset_2_from_1 = light_2_coordinates.subtract(light_1_coordinates);
            c_vector offset_3_from_1 = light_3_coordinates.subtract(light_1_coordinates);

            c_light[][] aligned_lights = try_align_lights(untangled_lights, offset_2_from_1, offset_3_from_1, pretty, display_action);

            if (aligned_lights == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine();
                Console.WriteLine($"Failed to find alignment.");
                Console.ResetColor();

                return;
            }

            // Then find 2026's coordinates given that we know 1's coordinates.

            c_vector position_1 = get_position(aligned_lights, 1);
            c_vector position_2026 = get_position(aligned_lights, 2026);
            c_vector offset_2026_from_1 = position_2026.subtract(position_1);

            c_vector light_2026_coordinates = light_1_coordinates.add(offset_2026_from_1);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {light_2026_coordinates.to_string()}");
            Console.ResetColor();
        }
    }
}
