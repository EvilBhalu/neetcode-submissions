public class Solution {
    public int LeastInterval(char[] tasks, int n) 
    {
        Dictionary <char, int> fd = new();
        foreach (char c in tasks)
        {
            fd[c] = fd.GetValueOrDefault(c) + 1;
        }

        PriorityQueue<int, int> pq = new();
        foreach (int c in fd.Values)
        {
            pq.Enqueue (c, -c);
        }

        int time = 0;

        while (pq.Count > 0)
        {
            List<int> ml = new();
            int done = 0;

            for (int i=0; i< n+1 && pq.Count > 0; i++)
            {
                int c = pq.Dequeue() - 1;
                done++;
                if (c > 0)
                    ml.Add (c);
            }

            foreach (int c in ml)
                pq.Enqueue (c, -c);
            
            time += pq.Count == 0 ? done : n+1;
        }

        return time;
    }
}
