class Solution:
    def findDuplicate(self, nums: list[int]) -> int:
        for num in nums:
            x = abs(num)
            if nums[x-1] < 0: 
                return abs(num)

            nums[x-1] = -1 * nums[x-1]
