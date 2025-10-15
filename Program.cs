namespace LeetCode_292
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }

        public class Solution
        {
            public bool CanWinNim(int n)
            {
                if ((n % 4) == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
    }
}
