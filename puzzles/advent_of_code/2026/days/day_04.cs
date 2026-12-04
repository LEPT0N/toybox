using advent_of_code_common.extensions;
using advent_of_code_common.input_reader;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace advent_of_code_2026.days
{
    internal class day_04
    {
        [DebuggerDisplay("{value}", Type = "s_color")]
        internal struct s_color
        {
            public char value { set; get; }

            public ConsoleColor get_color(ConsoleColor default_color = ConsoleColor.Gray)
            {
                switch (value)
                {
                    case 'r': return ConsoleColor.Red;
                    case 'o': return ConsoleColor.DarkYellow; // WTF this is orange erasure.
                    case 'y': return ConsoleColor.Yellow;
                    case 'g': return ConsoleColor.Green;
                    case 'b': return ConsoleColor.Blue;
                    case 'v': return ConsoleColor.Magenta;
                    default: return default_color;
                }
            }

            public void display(ConsoleColor default_color = ConsoleColor.Gray)
            {
                Console.ForegroundColor = get_color(default_color);
                Console.Write(value);
                Console.ResetColor();
            }
        }

        internal static void display_barcode(s_color[] barcode)
        {
            barcode.for_each(color => color.display());
        }

        internal static void display_barcode(s_color[] barcode, s_color[] stamp)
        {
            for (int barcode_index = 0, stamp_index = 0;
                barcode_index < barcode.Length;
                barcode_index++, stamp_index = (stamp_index + 1) % stamp.Length)
            {
                barcode[barcode_index].display(stamp[stamp_index].get_color());
            }
        }

        internal static s_color[][] parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            List<s_color[]> input = [];

            while (input_reader.has_more_lines())
            {
                List<s_color> barcode = [];

                foreach (char c in input_reader.read_line())
                {
                    barcode.Add(new s_color { value = c });
                }

                input.Add(barcode.ToArray());
            }

            return input.ToArray();
        }

        internal static bool can_stamp_barcode(s_color[] barcode, ref s_color[] stamp)
        {
            // Roll the stamp along the barcode.
            for (int barcode_index = 0, stamp_index = 0;
                barcode_index < barcode.Length;
                barcode_index++, stamp_index = (stamp_index + 1) % stamp.Length)
            {
                if (barcode[barcode_index].value == '?')
                {
                    // If you hit a '?' on the barcode, it doesn't matter what the stamp is, so keep rolling.
                    continue;
                }
                else if (stamp[stamp_index].value == '?')
                {
                    // Else, if you hit a '?' on the stamp, transfer the barcode color to the stamp.
                    stamp[stamp_index] = barcode[barcode_index];
                }
                else if (stamp[stamp_index].value != barcode[barcode_index].value)
                {
                    // Else, if the stamp and barcode colors don't match at this index, this stamp cannot stamp the barcode.
                    return false;
                }
                else
                {
                    // Else, the stamp matches the barcode at this index.
                }
            }

            // No mismatches were found, so the stamp CAN stamp the barcode.
            return true;
        }

        internal static int find_smallest_stamp(s_color[] barcode, bool pretty)
        {
            // Loop through all possible stamp sizes for this barcode.
            for (int stamp_size = 1; stamp_size <= barcode.Length; stamp_size++)
            {
                s_color[] stamp = new s_color[stamp_size];
                Array.Fill(stamp, new s_color { value = '?' });

                // If this stamp size can stamp the barcode, then return.
                if (can_stamp_barcode(barcode, ref stamp))
                {
                    if (pretty)
                    {
                        Console.Write("Barcode ");
                        display_barcode(barcode);
                        Console.Write(" can be stamped by ");
                        display_barcode(stamp);
                        Console.Write($" for a cost of {stamp.Length}, which produces ");
                        display_barcode(barcode, stamp);
                        Console.WriteLine(" !");
                    }

                    return stamp.Length;
                }
            }

            throw new Exception("It's always possible to find a stamp.");
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            s_color[][] barcodes = parse_input(input_reader, pretty);

            int result = barcodes.Select(barcode => find_smallest_stamp(barcode, pretty)).Sum();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            s_color[][] barcodes = parse_input(input_reader, pretty);

            s_color[] barcode = barcodes.SelectMany(barcode => barcode).ToArray();

            int result = find_smallest_stamp(barcode, pretty);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }
    }
}
