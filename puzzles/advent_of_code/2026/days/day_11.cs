using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using advent_of_code_common.extensions;
using advent_of_code_common.input_reader;

namespace advent_of_code_2026.days
{
    internal class day_11
    {
        //[DebuggerDisplay("[{low}, {high}]", Type = "c_range")]
        //internal class c_range(Int64 l, Int64 h)
        //{
        //    private Int64 low = l;
        //    private Int64 high = h;
        //}

        internal abstract class i_value(Int64 i)
        {
            protected Int64 value = i;

            public Int64 get_value() { return value; }
            public abstract void set_value(Int64 input);

            public static i_value parse(
                Dictionary<string, c_variable_value> variables,
                string input)
            {
                i_value result = null;
                if (Int64.TryParse(input, out Int64 left_input))
                {
                    result = new c_constant_value(left_input);
                }
                else if (variables.TryGetValue(input, out c_variable_value variable_value))
                {
                    result = variable_value;
                }

                return result;
            }
        }

        [DebuggerDisplay("{value}", Type = "c_constant_value")]
        internal class c_constant_value(Int64 i) : i_value(i)
        {
            public override void set_value(Int64 v)
            {
                throw new Exception("Constant values can't be updated!");
            }
        }

        [DebuggerDisplay("{name}", Type = "c_variable_value")]
        internal class c_variable_value(string n, Int64 i) : i_value(i)
        {
            private readonly string name = n;

            public override void set_value(Int64 v) { value = v; }
        }

        internal interface i_conditional
        {
            public bool check();

            public static i_conditional parse(
                Dictionary<string, c_variable_value> variables, 
                string input)
            {
                i_conditional result = null;

                if (!string.IsNullOrEmpty(input))
                {
                    string[] conditional_input = input.Split(' ');

                    i_value left_value = i_value.parse(variables, conditional_input[0]);
                    i_value right_value = i_value.parse(variables, conditional_input[2]);

                    if (conditional_input[1] == "<")
                    {
                        result = new c_less_than_conditional(left_value, right_value);
                    }
                    else if (conditional_input[1] == ">")
                    {
                        result = new c_greater_than_conditional(left_value, right_value);
                    }
                    else
                    {
                        throw new Exception($"Unexpected conditional operator '{conditional_input[1]}'");
                    }
                }
                else
                {
                    result = new c_true_conditional();
                }

                return result;
            }

            // public c_range get_true_range;
        }

        [DebuggerDisplay("true", Type = "c_true_conditional")]
        internal class c_true_conditional : i_conditional
        {
            public bool check() { return true; }
        }

        [DebuggerDisplay("{left} < {right}", Type = "c_less_than_conditional")]
        internal class c_less_than_conditional(i_value l, i_value r) : i_conditional
        {
            private i_value left = l;
            private i_value right = r;

            public bool check()
            {
                return left.get_value() < right.get_value();
            }
        }

        [DebuggerDisplay("{left} > {right}", Type = "c_greater_than_conditional")]
        internal class c_greater_than_conditional(i_value l, i_value r) : i_conditional
        {
            private i_value left = l;
            private i_value right = r;

            public bool check()
            {
                return left.get_value() > right.get_value();
            }
        }

        internal abstract class i_operation(i_value o, i_value l, i_value r, i_conditional c)
        {
            protected i_value output = o;
            protected i_value left = l;
            protected i_value right = r;
            protected i_conditional conditional = c;

            public abstract void compute();
            // public abstract void compute_backwards();

            public static i_operation parse(
                Dictionary<string, c_variable_value> variables,
                string input,
                i_conditional conditional)
            {
                i_operation result = null;

                string[] split_input = input.Split(' ');

                i_value output_value = i_value.parse(variables, split_input[0]);
                i_value input_left_value = i_value.parse(variables, split_input[2]);
                i_value input_right_value = i_value.parse(variables, split_input[4]);

                if (split_input[3] == "+")
                {
                    result = new c_add_operation(output_value, input_left_value, input_right_value, conditional);
                }
                else if (split_input[3] == "-")
                {
                    result = new c_subtract_operation(output_value, input_left_value, input_right_value, conditional);
                }
                else
                {
                    throw new Exception($"Unexpected conditional operator '{split_input[3]}'");
                }

                return result;
            }
        }

        [DebuggerDisplay("{output} = {left} + {right} if {conditional}", Type = "c_add_operation")]
        internal class c_add_operation(i_value o, i_value l, i_value r, i_conditional c) : i_operation(o, l, r, c)
        {
            public override void compute()
            {
                if (conditional.check())
                {
                    output.set_value(left.get_value() + right.get_value());
                }
            }

            //public override void compute_backwards()
            //{
                
            //}
        }

        [DebuggerDisplay("{output} = {left} - {right} if {conditional}", Type = "c_subtract_operation")]
        internal class c_subtract_operation(i_value o, i_value l, i_value r, i_conditional c) : i_operation(o, l, r, c)
        {
            public override void compute()
            {
                if (conditional.check())
                {
                    output.set_value(left.get_value() - right.get_value());
                }
            }

            //public override void compute_backwards()
            //{

            //}
        }

        internal static (Dictionary<string, c_variable_value>, i_operation[]) parse_input(
            in c_input_reader input_reader,
            in bool pretty)
        {
            Dictionary<string, c_variable_value> variables = [];
            c_variable_value acc = new c_variable_value("acc", 2026);
            variables["acc"] = acc;

            List<i_operation> operations = [];

            while (input_reader.has_more_lines())
            {
                string[] line_input = input_reader.read_line().Split(" if ");

                i_conditional conditional = i_conditional.parse(variables, line_input.Length > 1 ? line_input[1] : null);

                i_operation operation = i_operation.parse(variables, line_input[0], conditional);

                operations.Add(operation);
            }

            return (variables, operations.ToArray());
        }

        public static void part_1(
            c_input_reader input_reader,
            bool pretty)
        {
            (Dictionary<string, c_variable_value> variables, i_operation[] operations) = parse_input(input_reader, pretty);

            variables["acc"].set_value(2026);

            operations.for_each(o => o.compute());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {variables["acc"].get_value()}");
            Console.ResetColor();
        }

        public static void part_2(
            c_input_reader input_reader,
            bool pretty)
        {
            (Dictionary<string, c_variable_value> variables, i_operation[] operations) = parse_input(input_reader, pretty);

            //variables["acc"].set_value(507);

            //List<c_range> ranges = [];
            //ranges.Add(new c_range(2026, 2026));

            //for (int i = operations.Length - 1; i >= 0; i--)
            //{
            //    ranges = operations[i].compute_backwards(ranges);
            //}

            //output all ranges.

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine($"Result = {variables["acc"].get_value()}");
            Console.ResetColor();
        }
    }
}
