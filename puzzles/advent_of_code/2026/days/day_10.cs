using advent_of_code_common.display_helpers;
using advent_of_code_common.extensions;
using advent_of_code_common.grid;
using advent_of_code_common.input_reader;
using advent_of_code_common.int_math;
using advent_of_code_common.min_heap;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace advent_of_code_2026.days
{
    internal class day_10
    {
        private static readonly char k_wall_input_char = '#';
        private static readonly char k_robot_char = '@';
        private static readonly char k_safehouse_char = 'S';
        private static readonly char k_wall_char = special_characters.k_box_icon_filled;

        [DebuggerDisplay("{display_char,nq} {position}", Type = "c_lakebed_cell")]
        internal class c_lakebed_cell(c_vector p, bool b) : c_grid_cell(p, b)
        {
            public bool is_robot = false;
            public bool is_safehouse = false;

            public char display_char
            {
                get
                {
                    if (blocked)
                    {
                        return k_wall_char;
                    }
                    else if (is_robot)
                    {
                        return k_robot_char;
                    }
                    else if (is_safehouse)
                    {
                        return k_safehouse_char;
                    }
                    else
                    {
                        return ' ';
                    }
                }
            }

            public override void display()
            {
                if (blocked)
                {
                    Console.ResetColor();
                    Console.Write(display_char);
                }
                else if (is_robot)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(display_char);
                    Console.ResetColor();
                }
                else if (is_safehouse)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(display_char);
                    Console.ResetColor();
                }
                else
                {
                    base.display();
                }
            }
        }

        [DebuggerDisplay("todo", Type = "c_lakebed")]
        internal class c_lakebed : c_grid<c_lakebed_cell>
        {
            private List<c_lakebed_cell> robots = [];
            private List<c_lakebed_cell> safehouses= [];

            public c_lakebed(
                c_input_reader input_reader)
            {
                initialize(input_reader);
            }

            protected override c_lakebed_cell create_cell(
                char input_char,
                c_vector position)
            {
                c_lakebed_cell cell = new(position, input_char == k_wall_input_char);

                if (input_char == k_robot_char)
                {
                    cell.is_robot = true;
                    robots.Add(cell);
                }
                else if (input_char == k_safehouse_char)
                {
                    cell.is_safehouse = true;
                    safehouses.Add(cell);
                }

                return cell;
            }

            // Run c_grid's solver, but once from each safehouse.
            public void compute_distances_to_safehouses()
            {
                clear_distances_to_end();

                foreach (c_lakebed_cell cell in safehouses)
                {
                    compute_distances_to_end(null, cell);
                }
            }

            // Calculate Part 1's score.
            public Int64 get_score()
            {
                return robots.Select(r => r.distance_to_end).Sum();
            }

            // c_multistate used to keep the state of all robots at once.

            [DebuggerDisplay("todo", Type = "c_multistate_comparer")]
            private class c_multistate(List<c_lakebed_cell> r)
            {
                public List<c_lakebed_cell> robots = r;
                public int distance_travelled = 0;
                public e_direction direction_to_end = e_direction.none;
                public c_multistate previous_state = null;
            }


            [DebuggerDisplay("todo", Type = "c_multistate_comparer")]
            private class c_multistate_minheap_comparer : IComparer<c_multistate>
            {
                public int Compare(
                    c_multistate a,
                    c_multistate b)
                {
                    // Faster version needed for my real inputs
                    int a_heuristic = a.robots.Select(r => r.distance_to_end).Max();
                    int b_heuristic = b.robots.Select(r => r.distance_to_end).Max();
                    return (a_heuristic + a.distance_travelled).CompareTo(b_heuristic + b.distance_travelled);

                    // Sufficient for the example inputs
                    // return a.distance_travelled.CompareTo(b.distance_travelled);
                }
            }

            [DebuggerDisplay("todo", Type = "c_multistate_hashset_comparer")]
            private class c_multistate_hashset_comparer : IEqualityComparer<c_multistate>
            {
                public bool Equals(c_multistate a, c_multistate b)
                {
                    for (int i = 0; i < a.robots.Count; i++)
                    {
                        if (!a.robots[i].position.equal_to(b.robots[i].position))
                        {
                            return false;
                        }
                    }

                    return true;
                }

                public int GetHashCode(c_multistate s)
                {
                    HashCode hash = new HashCode();

                    for (int i = 0; i < s.robots.Count(); i++)
                    {
                        hash.Add(i);
                        hash.Add(s.robots[i].position.x);
                        hash.Add(s.robots[i].position.y);
                    }

                    return hash.ToHashCode();
                }
            }

            // Part 2's 'run each robot in parallel' solver.
            public Int64 compute_broadcast_distances_to_safehouses(bool pretty)
            {
                compute_distances_to_safehouses();

                c_min_heap<c_multistate> states_to_consider = new c_min_heap<c_multistate>(new c_multistate_minheap_comparer());

                HashSet<c_multistate> states_considered = new HashSet<c_multistate>(new c_multistate_hashset_comparer());

                // Add robot start position as the first state.
                c_multistate first_state = new c_multistate(robots.ToList());
                states_considered.Add(first_state);
                states_to_consider.add(first_state);

                // Keep looping as long as we have new states to consider.
                while(!states_to_consider.empty())
                {
                    c_multistate state = states_to_consider.remove();

                    // Try advancing each state in all four directions.
                    foreach (e_direction direction in k_cell_neighbors)
                    {
                        // New states advance each robot in that direction if possible, otherwise they stay put.
                        c_multistate new_state = new c_multistate(state.robots.Select(robot =>
                        {
                            c_lakebed_cell neighbor = cells.try_get_index(robot.position.add(direction));

                            return (neighbor != null && !neighbor.blocked) ? neighbor : robot;
                        }).ToList());

                        new_state.distance_travelled = state.distance_travelled + 1;
                        new_state.direction_to_end = direction;
                        new_state.previous_state = state;

                        // Check if we either haven't considered this new state before, OR we have but this one is better.
                        states_considered.TryGetValue(new_state, out c_multistate equivalent_state);

                        if (equivalent_state == null || new_state.distance_travelled < equivalent_state.distance_travelled)
                        {
                            // Record this new state.
                            states_considered.Add(new_state);
                            states_to_consider.add(new_state);

                            // Without this section, this algorithm is still sound, but it's too slow on my real inputs.
                            // I'm not sure why, but adding this still always gives the correct answer.
                            // I would have thought there could be other possibilities to consider, still. Oh well!
                            states_considered.TryGetValue(new c_multistate(safehouses), out c_multistate fast_result);

                            if (fast_result != null)
                            {
                                print_path(fast_result, pretty);

                                return new_state.distance_travelled;
                            }
                        }
                    }
                }

                states_considered.TryGetValue(new c_multistate(safehouses), out c_multistate result);

                print_path(result, pretty);

                return result.distance_travelled;
            }

            // Display the found path step by step.
            private void print_path(c_multistate final_state, bool pretty)
            {
                string result_summary = "";

                if (pretty)
                {
                    // Reverse the path so we can show them in order.
                    List<c_multistate> path = [];
                    for (c_multistate path_step = final_state; path_step != null; path_step = path_step.previous_state)
                    {
                        path.Add(path_step);
                    }
                    path.Reverse();

                    // If it's too long don't bother.
                    if (path.Count < 100)
                    {
                        // Display each step.
                        foreach (c_multistate path_step in path)
                        {
                            result_summary += path_step.direction_to_end.to_char();

                            Console.WriteLine($"Number of commands = {path_step.distance_travelled}, Direction for step = {path_step.direction_to_end.to_char()}");

                            display(path_step);
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Path Summary = {final_state.distance_travelled}: {result_summary}");
                Console.ResetColor();
            }

            private void display(c_multistate state)
            {
                cells.display(cell =>
                {
                    if (state.robots.Contains(cell))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(k_robot_char);
                        Console.ResetColor();
                    }
                    else if (safehouses.Contains(cell))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(k_safehouse_char);
                        Console.ResetColor();
                    }
                    else if (cell.blocked)
                    {
                        Console.Write(k_wall_char);
                    }
                    else
                    {
                        Console.Write(' ');
                    }
                });
            }
        }

        internal static c_lakebed[] parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            List<c_lakebed> lakebeds = [];

            while (input_reader.has_more_lines())
            {
                lakebeds.Add(new c_lakebed(input_reader));
            }

            return lakebeds.ToArray();
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            c_lakebed[] lakebeds = parse_input(input_reader, pretty);

            if (pretty)
            {
                lakebeds.for_each(l => l.display());
            }

            lakebeds.for_each(l => l.compute_distances_to_safehouses());

            if (pretty)
            {
                lakebeds.for_each(l => l.display());
            }

            Int64 result = lakebeds
                .Select(l => l.get_score())
                .Aggregate(1L, (x, y) => x * y);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            c_lakebed[] lakebeds = parse_input(input_reader, pretty);

            Int64 result = lakebeds
                .Select(l => l.compute_broadcast_distances_to_safehouses(pretty))
                .Aggregate(1L, (x, y) => x * y);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }
    }
}
