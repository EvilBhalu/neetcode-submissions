public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) 
    {
        var result = new List<List<int>>();
        var bag = new List<int>();

        void Backtrack (int start, int target)
        {
            for (int i=start; i<nums.Length; i++)
            {
                bag.Add (nums[i]);
                if (total (bag) == target)
                {
                    result.Add (new List<int>(bag));
                }
                else if (total (bag) < target)
                {
                    Backtrack (i, target);
                }
                bag.RemoveAt (bag.Count - 1);
            }
        }   

        Backtrack (0, target);
        return result; 
    }

    private int total (List<int> ml)
    {
        var total = 0;
        foreach(int n in ml)
        {
            total += n;
        }
        return total;
    }
}
