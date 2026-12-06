class MedianFinder:

    def __init__(self):
        self.maxHeap = []
        self.minHeap = []

    def addNum(self, num: int) -> None:
        heapq.heappush(self.maxHeap, -num)

        maxValue = -heapq.heappop(self.maxHeap)
        heapq.heappush(self.minHeap, maxValue)

        if (len(self.minHeap) > len(self.maxHeap)):
            minValue = heapq.heappop(self.minHeap)
            heapq.heappush(self.maxHeap, -minValue)

    def findMedian(self) -> float:
        if (len(self.maxHeap) > len(self.minHeap)):
            return -self.maxHeap[0]
        
        return (-self.maxHeap[0] + self.minHeap[0]) / 2