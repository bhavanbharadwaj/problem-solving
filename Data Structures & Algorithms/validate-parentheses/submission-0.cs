public class Solution {
    public bool IsValid(string s) {
        

        Dictionary<char, char> chars = new()
        {
            { ')', '(' },
            { '}', '{' },
            { ']', '[' }
        };

        Stack<char> stack = new();

        foreach(var chr in s)
        {
            if (chars.ContainsKey(chr))
            {
                if (stack.Count == 0)
                   return false;

                if (stack.Pop() != chars[chr])
                   return false;
            } 

            else
            {
                stack.Push(chr);
            }
        }

        return stack.Count == 0;
    }
}
