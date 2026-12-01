public class Solution {
    public int LongestConsecutive(int[] nums) 
    {
        HashSet<int> hs = new(nums);
        int longest = 0;

        foreach (int i in hs)
        {
            if (!hs.Contains (i-1))
            {
                int length = 1;

                while (hs.Contains (i + length))
                {
                    length++;
                }

                longest = Math.Max (longest, length);
            }
        }

        return longest;
    }
}
