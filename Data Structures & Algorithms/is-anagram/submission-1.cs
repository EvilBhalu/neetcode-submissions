public class Solution {
    public bool IsAnagram(string s, string t) 
    {
        Dictionary <char, int> d1 = new();
        foreach (var c in s)
        {
            d1[c] = d1.GetValueOrDefault(c) + 1;
        }

        Dictionary <char, int> d2 = new();
        foreach (var c in t)
        {
            d2[c] = d2.GetValueOrDefault(c) + 1;
        }

        if (d1.Count != d2.Count)
            return false;

        foreach (var kvp in d1)
        {
            if (!d2.ContainsKey (kvp.Key))
                return false;
            
            else
            {
                if (d1[kvp.Key] != d2[kvp.Key])
                    return false;
            }
        }

        return true;
    }
}
