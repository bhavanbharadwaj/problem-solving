class Solution:
    def isValid(self, s: str) -> bool:
        chars = { 
            '}':'{', 
            ')':'(', 
            ']':'[' 
        }
        stack = collections.deque()
        for char in s:
            if char in chars:
                if not stack:
                    return False
                
                x = stack.pop()

                if x != chars[char]:
                    return False

            else:
                stack.append(char)
        
        return len(stack) == 0