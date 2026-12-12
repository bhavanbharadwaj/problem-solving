import heapq
class Solution:
    def maxProduct(self, nums: List[int]) -> int:
        first = second = 0

        for x in nums:
            num = abs(x)

            if num > first:
                second = first
                first = num
            elif num > second:
                second = num
        
        return pow(10, 5) * first * second

        