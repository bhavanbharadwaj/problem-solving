public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> seen = new();
        int result = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            while (seen.Contains(s[right]))
            {
                seen.Remove(s[left]);
                left += 1;
            }

            seen.Add(s[right]);
            result = Math.Max(result, right - left + 1);
        }

        return result;
    }
}
