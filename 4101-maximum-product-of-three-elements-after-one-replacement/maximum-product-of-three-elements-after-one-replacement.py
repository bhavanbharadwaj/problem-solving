import heapq
class Solution:
    def maxProduct(self, nums: List[int]) -> int:
        heap = []
        for num in nums:
            heapq.heappush(heap, abs(num))

            if len(heap)>2:
                heapq.heappop(heap)
        
        return pow(10, 5) * heap[0] * heap[1]

        