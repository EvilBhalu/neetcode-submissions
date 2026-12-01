public class Solution {
    public bool IsValidSudoku(char[][] board) 
    {
        return CheckRows(board) && CheckCols(board) && CheckBoxes(board);   
    }

    private bool CheckRows(char[][] board)
    {
        for (int r=0; r<9; r++)
        {
            HashSet <char> hs = new();

            for (int c=0; c<9; c++)
            {
                var cell = board[r][c];

                if (cell == '.')
                    continue;

                if (!hs.Add(cell))
                    return false;
            }
        }

        return true;
    }

    private bool CheckCols(char[][] board)
    {
        for (int c=0; c<9; c++)
        {
            HashSet <char> hs = new();

            for (int r=0; r<9; r++)
            {
                var cell = board[r][c];

                if (cell == '.')
                    continue;

                if (!hs.Add(cell))
                    return false;
            }
        }

        return true;
    }

    private bool CheckBoxes(char[][] board)
    {
        for (int b=0; b<9; b++)
        {
            int startRow = (b / 3) * 3;
            int startCol = (b % 3) * 3;

            HashSet <char> hs = new();

            for (int dr=0; dr<3; dr++)
            {
                for (int dc=0; dc<3; dc++)
                {
                    var cell = board[startRow + dr][startCol + dc];

                    if (cell == '.')
                        continue;

                    if (!hs.Add(cell))
                        return false;
                }
            }
        }

        return true;
    }
}
