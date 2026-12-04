public class Solution {

    public string Encode(IList<string> strs) {
        StringBuilder result = new();

        foreach(var str in strs)
        {
            result.Append(str.Length.ToString() + "#" + str);
        }

        return result.ToString();
    }

    public List<string> Decode(string s) {
        int i = 0;
        List<string> result = new();
        while (i < s.Length)
        {
            int j = s.IndexOf('#', i);
            int length = int.Parse(s[i..j]);

            result.Add(s.Substring(j+1, length));

            i = j + 1 + length;
        }

        return result;
   }
}
