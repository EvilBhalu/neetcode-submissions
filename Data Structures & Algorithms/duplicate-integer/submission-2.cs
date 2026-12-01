public class Solution {
    public bool hasDuplicate(int[] nums) 
    {
        List <int> mh = new();

        foreach (var n in nums)
        {
            if (mh.Contains(n))
            {
                return true;
            }
            else
            {
                mh.Add (n);
            }
        }    

        return false;
    }
}