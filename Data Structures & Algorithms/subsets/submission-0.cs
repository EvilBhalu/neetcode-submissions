public class Solution {
    public List<List<int>> Subsets(int[] nums) 
    {
        var result = new List<List<int>>();
        var bag = new List<int>();

        void Backtrack(int start)
        {
            result.Add (new List<int>(bag));

            for (int i=start; i<nums.Length; i++)
            {
                bag.Add (nums[i]);
                Backtrack(i+1);
                bag.RemoveAt(bag.Count-1);
            }
        }    

        Backtrack (0);
        return result;
    }
}
