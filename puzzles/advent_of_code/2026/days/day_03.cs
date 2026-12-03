using System;
using System.Diagnostics;
using System.Drawing;
using advent_of_code_common.extensions;
using advent_of_code_common.grid;
using advent_of_code_common.input_reader;
using advent_of_code_common.int_math;

namespace advent_of_code_2026.days
{
    internal class day_03
    {
        [DebuggerDisplay("{blocked} {on_best_path}", Type = "c_forest_cell")]
        internal class c_forest_cell(c_vector p, bool b) : c_grid_cell(p, b)
        {
            public override void display()
            {
                ConsoleColor color = ConsoleColor.Black;
                char value = ' ';

                if (blocked)
                {
                    color = ConsoleColor.Green;
                    value = '#';

                    if (on_best_path)
                    {
                        color = ConsoleColor.Blue;
                    }
                }

                Console.ForegroundColor = color;
                Console.Write(value);
            }

            public override Color get_picture_color()
            {
                if (on_best_path)
                {
                    return Color.Blue;
                }
                else if (blocked)
                {
                    return Color.Green;
                }
                else
                {
                    return Color.Black;
                }
            }
        }

        [DebuggerDisplay("", Type = "c_forest")]
        internal class c_forest : c_grid<c_forest_cell>
        {
            public c_forest(
                c_input_reader input_reader)
            {
                initialize(input_reader);
            }

            protected override c_forest_cell create_cell(
                char input_char,
                c_vector position)
            {
                return new c_forest_cell(position, input_char == '#');
            }

            public int count_squares()
            {
                int result = 0;

                // Loop through each cell in the grid, looking for a blocked one.
                for (int row1 = 0; row1 < cells.Length; row1++)
                {
                    for (int col1 = 0; col1 < cells[row1].Length; col1++)
                    {
                        if (cells[row1][col1].blocked)
                        {
                            // Scan down to find another blocked one in this column.
                            for (int row2 = row1 + 1; row2 < cells.Length; row2++)
                            {
                                if (cells[row2][col1].blocked)
                                {
                                    // See if there are two more blocked ones to make a square.
                                    int scale = row2 - row1;
                                    int col2 = col1 + scale;

                                    if (col2 < cells[row1].Length &&
                                        cells[row1][col2].blocked &&
                                        cells[row2][col2].blocked)
                                    {
                                        cells[row1][col1].on_best_path = true;
                                        cells[row2][col1].on_best_path = true;
                                        cells[row1][col2].on_best_path = true;
                                        cells[row2][col2].on_best_path = true;

                                        result++;
                                    }
                                }
                            }
                        }
                    }
                }

                return result;
            }

            public int count_crazy_squares()
            {
                int result = 0;

                // Loop through each cell in the grid, looking for a blocked one.
                c_vector first = new();
                for (first.row = 0; first.row < cells.Length; first.row++)
                {
                    for (first.col = 0; first.col < cells[first.row].Length; first.col++)
                    {
                        if (cells[first.row][first.col].blocked)
                        {
                            // Loop through all possible 'along' vectors for this square to find another blocked one.
                            c_vector along = new();

                            for (along.row = 0; along.row + first.row < cells.Length; along.row++)
                            {
                                for (along.col = 1; along.col + first.col < cells[first.row].Length; along.col++)
                                {
                                    c_vector second = first.add(along);

                                    if (cells.try_get_index(second).blocked)
                                    {
                                        // Check if two more make a square.
                                        c_vector across = along.rotate(e_axis.z, e_angle.angle_270);

                                        c_vector third = first.add(across);
                                        c_vector fourth = second.add(across);

                                        if (cells.is_valid_index(third) && cells.try_get_index(third).blocked &&
                                            cells.is_valid_index(fourth) && cells.try_get_index(fourth).blocked)
                                        {
                                            cells.try_get_index(first).on_best_path = true;
                                            cells.try_get_index(second).on_best_path = true;
                                            cells.try_get_index(third).on_best_path = true;
                                            cells.try_get_index(fourth).on_best_path = true;

                                            result++;
                                        }
                                    }
                                }
                            }

                        }
                    }
                }

                return result;
            }
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            c_forest forest = new (input_reader);

            int result = forest.count_squares();

            if (pretty)
            {
                forest.display();
            }

            if (main.options.Contains("png"))
            {
                forest.create_picture("day_3_part_1");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            c_forest forest = new(input_reader);

            int result = forest.count_crazy_squares();

            if (pretty)
            {
                forest.display();
            }

            if (main.options.Contains("png"))
            {
                forest.create_picture("day_3_part_2");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }
    }
}
