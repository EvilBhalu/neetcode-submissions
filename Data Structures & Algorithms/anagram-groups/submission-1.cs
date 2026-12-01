public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) 
    {
        Dictionary <string, List<string>> d = new();

        if (strs == null)
            return null;

        foreach (var str in strs)
        {
            var s = str.ToCharArray();
            Array.Sort (s);

            var key = new string (s);

            if (!d.ContainsKey (key))
            {
                d [key] = new List<string>();
            }

            d[key].Add (str);
        }

        return new List<List<string>> (d.Values);
    }
}
