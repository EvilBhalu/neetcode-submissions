public class Solution {
    /*
    // works for a few test cases but then hits TLE. O(n^2)

    public int[] ProductExceptSelf(int[] nums) 
    {
        int[] result = new int[nums.Length];

        for (int i=0; i<nums.Length; i++)
        {
            var numsList = nums.ToList();
            numsList.Remove (nums[i]);
            result [i] = FindProduct (numsList);
        }

        return result;
    }

    private int FindProduct (List<int> l)
    {
        int product = 1;
        foreach (int i in l)
        {
            product *= i;
        }
        return product;
    }
    */

    public int[] ProductExceptSelf(int[] nums)
    {
        int n = nums.Length;

        int[] prefix = new int[n];
        int[] suffix = new int[n];

        prefix[0] = 1;
        for (int i=1; i<n; i++)
        {
            prefix[i] = prefix[i-1] * nums[i-1];
        }

        suffix[n-1] = 1;
        for (int i=n-2; i>=0; i--)
        {
            suffix[i] = suffix[i+1] * nums[i+1];
        }

        int[] result = new int[n];
        for (int i=0; i<n; i++)
        {
            result[i] = prefix[i] * suffix[i];
        }
        return result;
    }
}
