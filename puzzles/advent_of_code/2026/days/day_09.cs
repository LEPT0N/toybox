using advent_of_code_common.display_helpers;
using advent_of_code_common.extensions;
using advent_of_code_common.grid;
using advent_of_code_common.input_reader;
using advent_of_code_common.int_math;
using System;
using System.Diagnostics;
using System.Linq;

namespace advent_of_code_2026.days
{
    internal class day_09
    {
        [DebuggerDisplay("{display_char,nq}", Type = "c_mainboard_cell")]
        internal class c_mainboard_cell(c_vector p, bool b) : c_grid_cell(p, b)
        {
            private bool[] connected_directions = new bool[(int)e_direction.count];
            public bool repaired = false;

            public bool get_connected(e_direction direction) { return connected_directions[(int)direction]; }
            public void set_connected(e_direction direction)
            {
                connected_directions[(int)direction] = true;
            }

            public void set_connections(char input)
            {
                // To get a cool bug, do the tiny one, but start with just corners and leave middle blank:
                // F 7
                //    
                // L J

                switch (input)
                {
                    case '|':
                        set_connected(e_direction.up);
                        set_connected(e_direction.down);
                        repaired = true;
                        break;

                    case '-':
                        set_connected(e_direction.left);
                        set_connected(e_direction.right);
                        repaired = true;
                        break;

                    case 'F':
                        set_connected(e_direction.down);
                        set_connected(e_direction.right);
                        repaired = true;
                        break;

                    case '7':
                        set_connected(e_direction.down);
                        set_connected(e_direction.left);
                        repaired = true;
                        break;

                    case 'L':
                        set_connected(e_direction.up);
                        set_connected(e_direction.right);
                        repaired = true;
                        break;

                    case 'J':
                        set_connected(e_direction.up);
                        set_connected(e_direction.left);
                        repaired = true;
                        break;

                    // TODO explode.
                }
            }

            public UInt64 get_score()
            {
                if (!repaired)
                {
                    return 0;
                }

                switch (get_connected(e_direction.up), get_connected(e_direction.down), get_connected(e_direction.left), get_connected(e_direction.right))
                {
                    case (true, true, false, false): return 2;
                    case (false, false, true, true): return 3;
                    case (true, false, true, false): return 13;
                    case (true, false, false, true): return 11;
                    case (false, true, true, false): return 7;
                    case (false, true, false, true): return 5;

                    default: return 0;
                }
            }

            public char display_char
            {
                get
                {
                    if (blocked)
                    {
                        return '#';
                    }

                    switch (get_connected(e_direction.up), get_connected(e_direction.down), get_connected(e_direction.left), get_connected(e_direction.right))
                    {
                        case (false, false, false, false): return ' ';
                        case (true, true, false, false): return special_characters.k_box_icon_up_and_down;
                        case (false, false, true, true): return special_characters.k_box_icon_left_and_right;
                        case (true, false, true, false): return special_characters.k_box_icon_up_and_left;
                        case (true, false, false, true): return special_characters.k_box_icon_up_and_right;
                        case (false, true, true, false): return special_characters.k_box_icon_down_and_left;
                        case (false, true, false, true): return special_characters.k_box_icon_down_and_right;

                        default:
                            // TODO explode
                            return '?';
                    }
                }
            }

            public override void display()
            {
                Console.Write(display_char);
            }
        }

        [DebuggerDisplay("todo", Type = "c_mainboard")]
        internal class c_mainboard : c_grid<c_mainboard_cell>
        {
            public c_mainboard(
                c_input_reader input_reader)
            {
                initialize(input_reader);
            }

            protected override c_mainboard_cell create_cell(
                char input_char,
                c_vector position)
            {
                c_mainboard_cell cell = new(position, input_char == '#');

                cell.set_connections(input_char);

                return cell;
            }

            public UInt64 get_score(bool pretty = false)
            {
                UInt64 result = 0;
                c_vector cell_position = new(0, 0);

                for (cell_position.row = 0; cell_position.row < cells.Length; cell_position.row++)
                {
                    for (cell_position.col = 0; cell_position.col < cells[cell_position.row].Length; cell_position.col++)
                    {
                        UInt64 cell_base_score = cells.get_index(cell_position).get_score();
                        if (cell_base_score != 0)
                        {
                            UInt64 row_position_factor = (UInt64)cell_position.row;
                            UInt64 col_position_factor = (UInt64)cell_position.col * 1000;
                            UInt64 cell_score = cell_base_score * (1 + row_position_factor + col_position_factor);

                            if (pretty)
                            {
                                Console.WriteLine($"{cell_base_score} * (1 + {row_position_factor} + {col_position_factor}) = {cell_score}");
                            }

                            result += cell_score;
                        }
                    }
                }

                return result;
            }

            public void connect_links(bool pretty)
            {
                bool made_connection = true;

                while (made_connection)
                {
                    if (pretty)
                    {
                        display();
                    }

                    made_connection = try_connect_links();
                }
            }

            private bool try_connect_links()
            {
                bool made_connection = false;

                // Loop through all unrepaired cells.

                c_vector cell_position = new(0, 0);

                for (cell_position.row = 0; cell_position.row < cells.Length; cell_position.row++)
                {
                    for (cell_position.col = 0; cell_position.col < cells[cell_position.row].Length; cell_position.col++)
                    {
                        c_mainboard_cell cell = cells.get_index(cell_position);

                        if (!cell.blocked && !cell.repaired)
                        {
                            // Look at all the unblocked neighbors.

                            // Assume neighbors can't connect back to us.
                            e_tribool[] neighbor_state = new e_tribool[(int)e_direction.count];
                            Array.Fill(neighbor_state, e_tribool.no);

                            foreach (e_direction direction_to_neighbor in k_cell_neighbors)
                            {
                                c_vector neighbor_position = cell_position.add(direction_to_neighbor);

                                if (cells.try_get_index(neighbor_position, out c_mainboard_cell neighbor))
                                {
                                    if (!neighbor.blocked)
                                    {
                                        // Note if they want to connect back or not.

                                        e_direction direction_back = c_int_math.rotate(direction_to_neighbor, e_angle.angle_180);

                                        if (neighbor.get_connected(direction_back))
                                        {
                                            // That neighbor wants to connect to us, so we can back.
                                            neighbor_state[(int)direction_to_neighbor] = e_tribool.yes;
                                        }
                                        else if (neighbor.repaired)
                                        {
                                            // The neighbor is repaired but not to us.
                                            neighbor_state[(int)direction_to_neighbor] = e_tribool.no;
                                        }
                                        else
                                        {
                                            // Unsure what the neighbor could do.
                                            neighbor_state[(int)direction_to_neighbor] = e_tribool.unknown;
                                        }
                                    }
                                }
                            }

                            // Process the neighbor data.

                            if (neighbor_state.Count(n => n == e_tribool.yes) == 2)
                            {
                                k_cell_neighbors
                                    .Where(d => neighbor_state[(int)d] == e_tribool.yes)
                                    .for_each(d => cell.set_connected(d));

                                cell.repaired = true;
                                made_connection = true;
                            }
                            else if (neighbor_state.Count(n => n != e_tribool.no) == 2)
                            {
                                k_cell_neighbors
                                    .Where(d => neighbor_state[(int)d] != e_tribool.no)
                                    .for_each(d => cell.set_connected(d));

                                cell.repaired = true;
                                made_connection = true;
                            }
                        }
                    }
                }

                return made_connection;
            }
        }

        internal static void parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            while (input_reader.has_more_lines())
            {
                input_reader.read_line();
            }
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            c_mainboard board = new(input_reader);

            board.get_score();

            board.connect_links(pretty);

            UInt64 result = board.get_score();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            // parse_input(input_reader, pretty);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {0}");
            Console.ResetColor();
        }
    }
}
