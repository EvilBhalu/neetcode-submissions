public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) 
    {
        var result = new List<List<int>>();
        var bag = new List<int>();

        void Backtrack (int start, int target, int currentSum)
        {
            for (int i=start; i<nums.Length; i++)
            {
                bag.Add (nums[i]);                          //choose
                currentSum += nums[i];

                if (currentSum == target)
                {
                    result.Add (new List<int>(bag));        //take a photo of the bag
                }
                else if (currentSum < target)
                {
                    Backtrack (i, target, currentSum);                  //explore
                }

                bag.RemoveAt (bag.Count - 1);               //unchoose
                currentSum -= nums[i];
            }
        }   

        Backtrack (0, target, 0);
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
