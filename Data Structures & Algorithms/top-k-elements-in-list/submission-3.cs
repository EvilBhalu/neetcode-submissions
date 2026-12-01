public class Solution {
    public int[] TopKFrequent(int[] nums, int k) 
    {
        Dictionary<int, int> d = new();
        foreach (int i in nums)
        {
            d[i] = d.GetValueOrDefault(i) + 1;
        }    
        
        /*
        return d.OrderByDescending(pair => pair.Value)
                .Take(k)
                .Select(pair => pair.Key)
                .ToArray();
        */

        PriorityQueue <int, int> pq = new();
        foreach (var kvp in d)
        {
            pq.Enqueue (kvp.Key, kvp.Value);
            if (pq.Count > k)
                pq.Dequeue();
        }

        var res = new int [k];
        for (int i=0; i<k; i++)
        {
            res [i] = pq.Dequeue();
        }
        return res;
    }
}
