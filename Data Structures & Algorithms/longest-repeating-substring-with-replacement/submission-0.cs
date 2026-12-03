public class Solution {
    public int CharacterReplacement(string s, int k) 
    {
        int l=0, best=0, maxFreq=0;
        Dictionary<char, int> md = new();

        for (int r=0; r<s.Length; r++)
        {
            //Add n(r)
            md[s[r]] = md.GetValueOrDefault(s[r]) + 1;
            maxFreq = Math.Max(maxFreq, md[s[r]]);

            //validity check
            while ((r-l+1) - maxFreq > k)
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
