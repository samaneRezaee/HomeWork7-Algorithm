

namespace HomeWork7_Algorithm.task9_duplicate_
{
    public class Duplicate
    {
        public bool HasDuplicate(int[] nums)
        {
            HashSet<int> seen = new HashSet<int>();

            foreach (int x in nums)
            {
                if (!seen.Add(x))
                    return true;
            }
            return false;
        }
    }
}
