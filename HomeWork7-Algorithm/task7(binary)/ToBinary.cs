


namespace HomeWork7_Algorithm.task7_binary_
{
    public class ToBinary
    {
        public string ChangeToBinary(int decimalNum)
        {
       
                uint u = unchecked((uint)decimalNum);

                string result = "";
                for (int i = 31; i >= 0; i--)
                {
                    result += ((u >> i) & 1);
                }

   
                if (decimalNum >= 0)
                {
                    result = result.TrimStart('0');
                    if (result == "")
                        return "0";
                }

                return result;
            
        }
    }
}
