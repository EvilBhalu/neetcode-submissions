public class Solution {
    public int MaxProfit(int[] prices) 
    {
        int l=0, best=0;

        for (int r=0; r<prices.Length; r++)
        {
            //add r
            //skip this step in stock question

            //validity check
            while (prices[l] > prices[r])
            {
                l++;
            }

            //update best
            best = Math.Max (best, prices[r] - prices[l]);
        }

        return best;
    }
}
