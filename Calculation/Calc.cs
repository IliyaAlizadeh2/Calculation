using System;
using System.Collections.Generic;
using System.Text;

namespace Calculation
{
    public class Calc
    {
        public bool IsOdd(int number)
        {
            return number % 2 != 0;
        }

        public bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        public bool IsPrime(int number)
        {
            if (number <= 1) return false;

            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }

        public bool IsPalindrom(int number)
        {
            string s = number.ToString();
            char[] arr = s.ToCharArray();
            Array.Reverse(arr);
            string rev = new string(arr);

            return s == rev;
        }
    }
}
