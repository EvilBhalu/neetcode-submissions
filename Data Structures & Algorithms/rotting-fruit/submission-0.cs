public class Solution {
    public int OrangesRotting(int[][] grid) 
    {
        int row = grid.Length;
        int col = grid[0].Length;

        Queue <(int row, int col, int min)> q = new();
        int fresh = 0, lastMinute = 0;

        for (int i=0; i<row; i++)
        {
            for (int j=0; j<col; j++)
            {
                if (grid[i][j] == 2)
                {
                    q.Enqueue((i,j, 0));
                }
                if (grid[i][j] == 1)
                {
                    fresh++;
                }
            }
        } 

        if (fresh == 0)
        return 0;

        void TryVisit (int r, int c, int mins)
        {
            bool oob = r<0 || r>=row || c<0 || c>= col;
            if (oob)
                return;

            if (grid[r][c] != 1)
                return;

            grid [r][c] = 2;
            fresh--;
            lastMinute = mins;
            q.Enqueue ((r,c,mins));
        }

        while (q.Count > 0)
        {
            var (currRow, currCol, currMin) = q.Dequeue();

            TryVisit (currRow + 1, currCol, currMin + 1);
            TryVisit (currRow - 1, currCol, currMin + 1);
            TryVisit (currRow, currCol + 1, currMin + 1);
            TryVisit (currRow, currCol - 1, currMin + 1);
        }

        return fresh > 0 ? -1 : lastMinute;
    }
}
