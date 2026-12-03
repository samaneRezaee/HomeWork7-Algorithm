

namespace HomeWork7_Algorithm.task8_permute_
{
    public class Permute
    {
        public void CreatePermute(char[] arr, int index)
        {
            if (index == arr.Length - 1)
            {
                Console.WriteLine(new string(arr));
                return;
            }

            for (int i = index; i < arr.Length; i++)
            {
                Swap(arr, index, i);        
                CreatePermute(arr, index + 1);    
                Swap(arr, index, i);        
            }
        }

        private void Swap(char[] arr, int i, int j)
        {
            char temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }
    }
}
