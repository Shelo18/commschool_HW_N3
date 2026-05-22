namespace commschool_HW_N3
{
    internal class Program
    {
        static void Main()
        {
            //Homework N3 - commschool

            //N1

            Console.Write("input: ");
            double number = Convert.ToDouble(Console.ReadLine());
            if (number % 5 == 0)
            {
                Console.WriteLine($"Yes, {number} is divisible by 5");
            }
            else
            {
                Console.WriteLine($"No, {number} is not divisible by 5");
            }
            Console.WriteLine();


            //N2
            Console.Write("X = ");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.Write("Y = ");
            double y = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine();

            Console.WriteLine($"X + Y = {x + y}");
            Console.WriteLine();

            double mx = Math.Max(x, y);
            double mn = Math.Min(x, y);
            Console.WriteLine($"X - Y = {mx - mn}");
            Console.WriteLine();

            Console.WriteLine($"X * Y = {x * y}");
            Console.WriteLine();

            if (mn == 0)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            else
            {
                Console.WriteLine($"X / Y = {x / y}");
            }
            Console.WriteLine();


            //N3
            Console.Write("input first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine();

            Console.Write("input second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine();

            double tempNum = num1;
            num1 = num2;
            num2 = tempNum;
            Console.WriteLine($"After swapping: first number = {num1}, second number = {num2}");
            Console.WriteLine();


            //N4
            Console.Write("input number: ");
            double num = Convert.ToDouble(Console.ReadLine());
            for(int i=1; i <= 10; i++)
            {
                Console.WriteLine($"{num} * {i} = {num * i}");
                Console.WriteLine();
            }
            Console.WriteLine();
            

            //N5
            Console.Write("input number: ");
            double inputNum = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine();

            Console.WriteLine($"Square of even numbers between 1 and {inputNum}: ");
            Console.WriteLine();
            for(int i=1; i <= inputNum; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i*i);
                    Console.WriteLine();
                }
            }
            Console.WriteLine();
        }
    }
}