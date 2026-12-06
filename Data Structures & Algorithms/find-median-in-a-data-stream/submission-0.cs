public class MedianFinder 
{
    PriorityQueue<int, int> minHeap;
    PriorityQueue<int, int> maxHeap; 

    public MedianFinder() 
    {
        minHeap = new PriorityQueue<int, int>();
        maxHeap = new PriorityQueue<int, int>();
    }
    
    public void AddNum(int num) 
    {
        maxHeap.Enqueue(num, -num);

        int maxValue = maxHeap.Dequeue();
        minHeap.Enqueue(maxValue, maxValue);

        if (minHeap.Count > maxHeap.Count)
        {
            int minValue = minHeap.Dequeue();
            maxHeap.Enqueue(minValue, -minValue);
        }
    }
    
    public double FindMedian() {
        if (maxHeap.Count > minHeap.Count)
           return maxHeap.Peek();

        return ((double)minHeap.Peek() + maxHeap.Peek()) / 2;
    }
}
