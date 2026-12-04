

namespace HomeWork7_Algorithm.Task4_palindrome_
{
    public class Palindrome
    {
        public bool IsPalindrome(int inputNum)
        {
            if (inputNum < 0)
                return false;

            int temp = inputNum;
            long reversedNum = 0;

            while (temp > 0)
            {
                reversedNum = reversedNum * 10 + temp % 10;
                temp /= 10;
            }

            return reversedNum == inputNum;
        }

        public  void PalindromeresultPrint(bool resultPalindrome)
        {
        
            if (resultPalindrome)
                Console.WriteLine("It is Palindrome.");
            else
                Console.WriteLine("It is not Palindrome!!!");
        }
    }
}
