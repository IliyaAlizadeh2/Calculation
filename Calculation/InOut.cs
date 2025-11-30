using System;
using System.Collections.Generic;
using System.Text;

namespace Calculation
{
    public class InOut
    {
        public int GetNumber()
        {
            while (true)
            {
                Console.Write("Please enter a number :");
                string input = Console.ReadLine();

                try
                {
                    int num = int.Parse(input);
                    return num;
                }
                catch
                {
                    Console.WriteLine("Enter a integer");
                }
            }
        }

        public void Print(string message)
        {
            Console.WriteLine(message);
        }
    }
}
