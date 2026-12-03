public class Solution {
    public bool IsPalindrome(string s) 
    {
        StringBuilder sb = new();

        foreach (char c in s)
        {
            if (char.IsLetterOrDigit(c))
            {
                sb.Append(c);
            }
        }  
        var cleaned = sb.ToString().ToLower();

        int l = 0;
        int r = sb.Length - 1;

        while (l < r)
        {
            if (cleaned[l] != cleaned[r])
            {
                return false;
            }
            else
            {
                l++;
                r--;
            }
        }

        return true;
    }
}
