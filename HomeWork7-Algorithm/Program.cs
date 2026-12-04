using HomeWork7_Algorithm.task_3_sum_digit_;
using HomeWork7_Algorithm.Task1_number_of_digit_;
using HomeWork7_Algorithm.task2_is_prime_;
using HomeWork7_Algorithm.Task4_palindrome_;
using HomeWork7_Algorithm.task5_GCD_;
using HomeWork7_Algorithm.task6_reverse_;
using HomeWork7_Algorithm.task7_binary_;
using HomeWork7_Algorithm.task8_permute_;
using HomeWork7_Algorithm.task9_duplicate_;
using SharedCore;
namespace HomeWork7_Algorithm
{
    public class Program
    {
        static void Main(string[] args)
        {

            //task 1 countDigit
            NumberOfDigit numberOfDigit = new NumberOfDigit();
            try
            {
                int inputNumForCountDigit = GetInputs.getInputNumInt();
                if (inputNumForCountDigit < 0)
                {
                    throw new Exception("Number must be positive.");
                }
                int count = numberOfDigit.CountDigit(inputNumForCountDigit);
                Console.WriteLine(count);

            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error: {ex.Message}");
            }

            //task2 IsPrime
            IsPrime isPrimeObj = new IsPrime();
            var inputNumToCheckIsPrime = GetInputs.getInputNum();
            bool resultIsPrime = isPrimeObj.isPrime(inputNumToCheckIsPrime);
            if (resultIsPrime)
                Console.WriteLine($"Input is a 'Prime Number' ");
            else
                Console.WriteLine($"Input is not a prime number!!!");
            Console.WriteLine();

            //task 3: sum digits
            SumDigit sumDigit = new SumDigit();
            var inputNumToSumDigit = GetInputs.getInputNum();
            var resultNum = sumDigit.SumDigitNum(inputNumToSumDigit);
            Console.WriteLine($"Sum of digits is: {resultNum}");

            //task 4 : Palindrome
            Palindrome palindrome = new Palindrome();
            int inputPalindrome = GetInputs.getInputNumInt();
            bool testPalindrome = palindrome.IsPalindrome(inputPalindrome);
            palindrome.PalindromeresultPrint(testPalindrome);

            //task 5: GCD
            Gcd gcd = new Gcd();

            long firstNum = GetInputs.getInputNum();

            long secondNum = GetInputs.getInputNum();

            Console.WriteLine($"The GCD between {firstNum} and {secondNum} is: {gcd.CalculateGcd(firstNum, secondNum)}");

            //task 6: Reverse number
            Reverse reverse = new Reverse();
            int inputToReverse = GetInputs.getInputNumInt();
            Console.WriteLine($"The reverse of input number is: {reverse.ReverseNumber(inputToReverse)}");

            //task 7: binary
            ToBinary toBinary = new ToBinary();
            int decimalInput = GetInputs.getInputNumInt();
            Console.WriteLine($"The binary of {decimalInput} is: {toBinary.ChangeToBinary(decimalInput)}");

            //task 8: permute
            Permute permute = new Permute();
            Console.Write("enter an string to permute: ");
            string s = Console.ReadLine();
            permute.CreatePermute(s.ToCharArray(), 0);

            //task 9: duplicate
            Duplicate duplicate = new Duplicate();
            int[] inputNumToFindDuplicate = GetInputs.GetInputArray();
            bool hasDup = duplicate.HasDuplicate(inputNumToFindDuplicate);
            if (hasDup) { Console.WriteLine("This array has duplicate."); }
            else { Console.WriteLine(" There is no duplicate."); }

        }//end of main method
    }
}
