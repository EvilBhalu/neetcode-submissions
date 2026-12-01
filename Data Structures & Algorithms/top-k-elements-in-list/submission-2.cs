public class Solution {
    public int[] TopKFrequent(int[] nums, int k) 
    {
        Dictionary<int, int> d = new();
        foreach (int i in nums)
        {
            d[i] = d.GetValueOrDefault(i) + 1;
        }    
        
        return d.OrderByDescending(pair => pair.Value)
                .Take(k)
                .Select(pair => pair.Key)
                .ToArray();
    }
}
