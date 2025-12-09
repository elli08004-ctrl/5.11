using System;
using System.Numerics;
namespace _5._11
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 2348, 42798, 2345, 32487, 32384 };

            Console.WriteLine("Talen är:");

            for (int i = 0; i < tal.Length; i++)
            {
                Console.WriteLine(tal[i] );
            }

            for (int i = 0; i < tal.Length; i++)
            {
                int lägretal = 0;
                int störretal = 0;

                for(int j = 0; j < tal.Length; j++)
                {
                    if (tal[j] < tal[i])
                    {
                        lägretal++;
                    }
                    else if (tal[i] < tal[j])
                    {
                        störretal++;
                    }
                }
                if (lägretal< tal.Length/2.0 && störretal < tal.Length/2.0)
                {
                    Console.WriteLine($"Medianen är {tal[i]}");
                    break;
                }
            }

            
        }
    }
}