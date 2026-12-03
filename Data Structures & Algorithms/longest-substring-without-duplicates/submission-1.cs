public class Solution {
    public int LengthOfLongestSubstring(string s) 
    {
        int l=0, best=0;
        Dictionary<char, int> md = new();

        for (int r=0; r<s.Length; r++)
        {
            //add n(r);
            md[s[r]] = md.GetValueOrDefault(s[r]) + 1;

            //validity check
            while (md[s[r]] > 1)
            {
                md[s[l]]--;
                l++;
            }

            //update best
            best = Math.Max (r-l+1, best);
        }

        return best;
    }
}
