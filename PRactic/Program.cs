
using System;

namespace PRactic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("First");
            double[] array = new double[10];
            Random random = new Random();

            int a = 0;
            int b = 0;
            int c = 0;

            Console.WriteLine("First");

            for (int i = 0; i < array.Length; i++)
            {
                // array[i] = int.Parse(Console.ReadLine()!);
                array[i] = Math.Round(random.Next(50, 100) + random.NextDouble(), 2);
                Console.Write(array[i] + " ");

                if ((int)array[i] % 2 == 0)
                {
                    a++;
                }

                if ((int)array[i] % 2 != 0)
                {
                    b++;
                }

                bool unique = true;

                for (int j = 0; j < i; j++)
                {
                    if (array[i] == array[j])
                    {
                        unique = false;
                    }
                }

                if (unique)
                {
                    c++;
                }
            }

            Console.WriteLine("\nEven: " + a);
            Console.WriteLine("Odd: " + b);
            Console.WriteLine("Unique: " + c);

            Console.ReadLine();
        }
        static void marks(string[] args)
        {
            Console.WriteLine("Second");

        }
    }




}

