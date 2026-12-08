public class KthLargest {

    PriorityQueue<int, int> pq = new();
    int pos = 0;

    public KthLargest(int k, int[] nums) 
    {
        pos = k;

        foreach (int n in nums)
        {
            pq.Enqueue (n,n);
            if (pq.Count > k)
            {
                pq.Dequeue();
            }
        }
    }
    
    public int Add(int val) 
    {
        pq.Enqueue (val, val);
        if (pq.Count > pos)
        {
            pq.Dequeue();
        }
        return pq.Peek();
    }
}
