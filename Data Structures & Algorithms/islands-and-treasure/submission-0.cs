public class Solution {
    public void islandsAndTreasure(int[][] grid) 
    {
        const int INF = 2147483647;

        int row = grid.Length;
        int col = grid[0].Length;

        Queue <(int row, int col)> q = new ();

        for (int i=0; i<row; i++)
        {
            for (int j=0; j<col; j++)
            {
                if (grid[i][j] == 0)
                {
                    q.Enqueue ((i, j));
                }
            }
        } 

        void TryVisit(int r, int c, int d)
        {
            bool oob = r<0 || r>=row || c<0 || c>= col;
            if (oob)
                return;

            if (grid[r][c] != INF)
                return;

            grid [r][c] = d;
            q.Enqueue ((r,c));
        }

        while (q.Count > 0)
        {
            var (currRow, currCol) = q.Dequeue();
            int next = grid[currRow][currCol] + 1;

            TryVisit (currRow + 1, currCol, next);
            TryVisit (currRow - 1, currCol, next);
            TryVisit (currRow, currCol + 1, next);
            TryVisit (currRow, currCol - 1, next);
        }
    }
}
