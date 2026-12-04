
namespace HomeWork7_Algorithm.task5_GCD_
{
    public class Gcd
    {
        public long CalculateGcd(long num1, long num2)
        {
            num1 = Math.Abs(num1);
            num2 = Math.Abs(num2);

            while (num2 != 0)
            {
                long temp = num2;
                num2 = num1 % num2;
                num1 = temp;
            }
            return num1;
        }

    }
}
