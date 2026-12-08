public class Solution {
    public int[][] KClosest(int[][] points, int k) 
    {
        PriorityQueue<int[], int> pq = new();

        foreach (int[] point in points)
        {
            int x = point [0];
            int y = point [1];

            int dist = ((x*x)+(y*y));

            pq.Enqueue (point, -dist);
            if (pq.Count > k)
                pq.Dequeue();
        } 

        int[][] result = new int [pq.Count][];
        int count = pq.Count;

        for (int i=0; i<count; i++)
        {
            var point = pq.Dequeue();
            result [i] = point;
        }

        return result;
    }
}
