public class Solution {
    public bool IsIsomorphic(string s, string t) 
    {
        if (s.Length != t.Length)
           return false;

        Dictionary<char, char> map_s = new();
        Dictionary<char, char> map_t = new();

        for(int i=0; i< s.Length; i++)
        {
            if (map_s.TryGetValue(s[i], out char mappedS))
            {
                if (mappedS != t[i])
                   return false;
            }
            else
            {
                map_s[s[i]] = t[i];
            }

            if (map_t.TryGetValue(t[i], out char mappedT))
            {
                if (mappedT != s[i])
                   return false;
            }
            else
            {
                map_t[t[i]] = s[i];
            }
        }

        return true;
    }
}