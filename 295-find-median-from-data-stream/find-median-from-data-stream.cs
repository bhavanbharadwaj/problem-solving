public class MedianFinder {

    public PriorityQueue<int, int> maxHeap;
    public PriorityQueue<int, int> minHeap;

    public MedianFinder() {
        maxHeap = new PriorityQueue<int, int>();
        minHeap = new PriorityQueue<int, int>();
    }
    
    public void AddNum(int num) {
        
        maxHeap.Enqueue(num, -num);

        int maxValue = maxHeap.Dequeue();
        minHeap.Enqueue(maxValue, maxValue);

        if (minHeap.Count > maxHeap.Count)
        {
            int minValue = minHeap.Dequeue();
            maxHeap.Enqueue(minValue, -minValue);
        }
    }
    
    public double FindMedian()
    {
        if (maxHeap.Count > minHeap.Count)
           return maxHeap.Peek();

        return ((double)minHeap.Peek() + maxHeap.Peek()) / 2;
    }
}
