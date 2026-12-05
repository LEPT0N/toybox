using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using advent_of_code_common.input_reader;

namespace advent_of_code_2026.days
{
    internal class day_05
    {
        internal interface i_button
        {
            public string to_string { get; }
            public int press(int input);
        }

        [DebuggerDisplay("{to_string,nq}", Type = "c_insert_button")]
        internal class c_insert_button(int v) : i_button
        {
            private readonly int value = v;

            public string to_string
            {
                get { return $"[{value}]"; }
            }

            public int press(int input)
            {
                return input * 10 + value;
            }
        }

        [DebuggerDisplay("{to_string,nq}", Type = "c_multiply_button")]
        internal class c_multiply_button(int v) : i_button
        {
            private readonly int value = v;

            public string to_string
            {
                get { return $"[*{value}]"; }
            }

            public int press(int input)
            {
                return input * value;
            }
        }

        [DebuggerDisplay("{to_string,nq}", Type = "c_divide_button")]
        internal class c_divide_button(int v) : i_button
        {
            private readonly int value = v;

            public string to_string
            {
                get { return $"[/{value}]"; }
            }

            public int press(int input)
            {
                return input / value;
            }
        }

        [DebuggerDisplay("{to_string,nq}", Type = "c_replace_button")]
        internal class c_replace_button(int o, int n) : i_button
        {
            private readonly int old_value = o;
            private readonly int new_value = n;

            public string to_string
            {
                get { return $"[{old_value}->{new_value}]"; }
            }

            public int press(int input)
            {
                int result = 0;
                int power = 1;

                do
                {
                    int remaining = (input / 10) * 10;
                    int current = input - remaining;

                    if (current == old_value)
                    {
                        current = new_value;
                    }

                    result += current * power;
                    power *= 10;

                    input = remaining / 10;
                }
                while (input > 0);

                return result;
            }
        }

        [DebuggerDisplay("{to_string,nq}", Type = "c_octal_button")]
        internal class c_octal_button() : i_button
        {
            public string to_string
            {
                get { return "[oct]"; }
            }

            public int press(int input)
            {
                int result = 0;
                int power = 1;

                while (input > 0)
                {
                    int remaining = (input / 8) * 8;
                    int current = input - remaining;

                    result += current * power;
                    power *= 10;

                    input = remaining / 8;
                }

                return result;
            }
        }

        [DebuggerDisplay("{to_string,nq}", Type = "c_backspace_button")]
        internal class c_backspace_button() : i_button
        {
            public string to_string
            {
                get { return "[bksp]"; }
            }

            public int press(int input)
            {
                return input / 10;
            }
        }

        internal static i_button[] parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            List<i_button> input = [];

            Regex k_insert_pattern = new Regex(@"^\[(\d+)\]$");
            Regex k_multiply_pattern = new Regex(@"^\[\*(\d+)\]$");
            Regex k_divide_pattern = new Regex(@"^\[/(\d+)\]$");
            Regex k_replace_pattern = new Regex(@"^\[(\d+)->(\d+)\]$");

            foreach (string button_text in input_reader.read_line().Split(' '))
            {
                if (button_text == "[oct]")
                {
                    input.Add(new c_octal_button());

                    continue;
                }
                
                if (button_text == "[bksp]")
                {
                    input.Add(new c_backspace_button());

                    continue;
                }

                {
                    Match insert_match = k_insert_pattern.Match(button_text);

                    if (insert_match.Success)
                    {
                        input.Add(new c_insert_button(int.Parse(insert_match.Groups[1].Value)));

                        continue;
                    }
                }

                {
                    Match multiply_match = k_multiply_pattern.Match(button_text);

                    if (multiply_match.Success)
                    {
                        input.Add(new c_multiply_button(int.Parse(multiply_match.Groups[1].Value)));

                        continue;
                    }
                }

                {
                    Match divide_match = k_divide_pattern.Match(button_text);

                    if (divide_match.Success)
                    {
                        input.Add(new c_divide_button(int.Parse(divide_match.Groups[1].Value)));

                        continue;
                    }
                }

                {
                    Match replace_match = k_replace_pattern.Match(button_text);

                    if (replace_match.Success)
                    {
                        input.Add(new c_replace_button(
                            int.Parse(replace_match.Groups[1].Value),
                            int.Parse(replace_match.Groups[2].Value)));

                        continue;
                    }
                }


            }

            return input.ToArray();
        }

        internal static void display_result(
            List<i_button> presses_so_far,
            int value)
        {
            string buttons = string.Join("", presses_so_far.Select(button => button.to_string));

            Console.WriteLine($"{value}: {buttons}");
        }

        internal static void press_buttons_1(
            i_button[] buttons,
            int current_value,
            int button_presses_remaining,
            HashSet<int> results,
            List<i_button> presses_so_far,
            bool pretty)
        {
            // Try pressing each button.
            foreach (i_button button in buttons)
            {
                int new_value = button.press(current_value);
                presses_so_far.Add(button);

                // If we haven't seen this result yet, then add it to the results.
                if (!results.Contains(new_value))
                {
                    results.Add(new_value);

                    if (pretty)
                    {
                        display_result(presses_so_far, new_value);
                    }
                }

                // If we're allowed more presses, then recurse.
                if (button_presses_remaining > 1)
                {
                    press_buttons_1(buttons, new_value, button_presses_remaining - 1, results, presses_so_far, pretty);
                }

                presses_so_far.RemoveAt(presses_so_far.Count - 1);
            }
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            i_button[] buttons = parse_input(input_reader, pretty);

            HashSet<int> possible_results = [];
            List<i_button> presses_so_far = [];
            press_buttons_1(buttons, 0, 3, possible_results, presses_so_far, pretty);

            int result = possible_results.Sum();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }

        internal static void press_buttons_2(
            i_button[] buttons,
            int current_value,
            HashSet<int> results,
            List<i_button> presses_so_far,
            bool pretty)
        {
            // Try pressing each button.
            foreach (i_button button in buttons)
            {
                int new_value = button.press(current_value);

                // Only continue if we found a new valid value.
                if (new_value <= 9999 && !results.Contains(new_value))
                {
                    presses_so_far.Add(button);

                    // Add this value to our results.
                    results.Add(new_value);
                    if (pretty)
                    {
                        display_result(presses_so_far, new_value);
                    }

                    // Recurse
                    press_buttons_2(buttons, new_value, results, presses_so_far, pretty);

                    presses_so_far.RemoveAt(presses_so_far.Count - 1);
                }
            }
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            i_button[] buttons = parse_input(input_reader, pretty);

            HashSet<int> possible_results = [];
            List<i_button> presses_so_far = [];
            press_buttons_2(buttons, 0, possible_results, presses_so_far, pretty);

            int result = possible_results.Sum();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {result}");
            Console.ResetColor();
        }
    }
}
