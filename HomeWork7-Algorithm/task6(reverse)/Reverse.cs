

namespace HomeWork7_Algorithm.task6_reverse_
{
    public class Reverse
    {
        public long ReverseNumber(int n)
        {
            int sign = n < 0 ? -1 : 1;
            n = Math.Abs(n);

            int rev = 0;
            while (n > 0)
            {
                rev = rev * 10 + n % 10; 
                n /= 10;                 
            }

            return rev * sign;
        }
    }
}
