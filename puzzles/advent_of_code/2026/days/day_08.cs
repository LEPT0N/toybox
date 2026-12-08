using System;
using System.Diagnostics;
using System.Linq;
using advent_of_code_common.extensions;
using advent_of_code_common.input_reader;

namespace advent_of_code_2026.days
{
    internal class day_08
    {
        [DebuggerDisplay("{seed}", Type = "c_password_generator")]
        internal class c_password_generator(string s, int ps, int pl)
        {
            private readonly string seed = s;
            private readonly int password_start_position = ps;
            private readonly int password_length = pl;

            public string generate_password(bool pretty)
            {
                if (pretty)
                {
                    Console.WriteLine(seed);
                }

                string payload = seed;
                int required_payload_length = password_start_position + password_length;

                for (int n = 1; payload.Length < required_payload_length; n++)
                {
                    string prefix = payload.Substring(0, n - 1);
                    string source = payload.Substring(n - 1, n);
                    string remainder = payload.Substring((2 * n) - 1);

                    string suffix = source.reverse();

                    if (pretty)
                    {
                        Console.Write($"{n,4}: ");

                        Console.Write(prefix);
                    
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(source);
                        Console.ResetColor();

                        Console.Write(remainder);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(suffix);
                        Console.ResetColor();

                        Console.WriteLine();
                    }

                    payload = payload + suffix;
                }

                return payload.Substring(password_start_position - 1, password_length);
            }
        }

        internal static c_password_generator parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            return new c_password_generator(
                input_reader.read_line().Split(' ').Last(),
                int.Parse(input_reader.read_line().Split(' ').Last()),
                int.Parse(input_reader.read_line().Split(' ').Last()));
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            c_password_generator generator = parse_input(input_reader, pretty);

            string result = generator.generate_password(pretty);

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
