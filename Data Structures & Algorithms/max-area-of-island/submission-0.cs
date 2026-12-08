public class Solution {
    public int MaxAreaOfIsland(int[][] grid) 
    {
        if (grid == null || grid.Length == 0)
            return 0;

        int row = grid.Length;
        int col = grid[0].Length;
        int maxArea = 0;

        for (int i=0; i<row; i++)
        {
            for (int j=0; j<col; j++)
            {
                if (grid[i][j] == 1)
                {
                    int area = visit (grid, i, j, row, col);
                    maxArea = Math.Max (area, maxArea);
                }
            }
        }    

        return maxArea;
    }

    private int visit (int[][] grid, int x, int y, int r, int c)
    {
        int area = 0;

        if (x<0 || x>=r || y<0 || y>=c || grid[x][y] != 1)
            return 0;

        grid[x][y] = 2;
        area++;

        area += visit (grid, x+1, y, r, c);
        area += visit (grid, x-1, y, r, c);
        area += visit (grid, x, y+1, r, c);
        area += visit (grid, x, y-1, r, c);

        return area;
    }
}
