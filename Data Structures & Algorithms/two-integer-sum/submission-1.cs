public class Solution {
    public int[] TwoSum(int[] nums, int target) 
    {
        Dictionary <int, int> d1 = new();

        for (int i=0; i<nums.Length; i++)
        {
            int comp = target - nums[i];

            if (!d1.ContainsKey (comp))
            {
                d1[nums[i]] = i;
            }
            else
            {
                return [d1[comp], i];
            }
        }

        return [0,0];
    }
}
