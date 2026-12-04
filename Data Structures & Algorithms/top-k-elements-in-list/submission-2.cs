public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> frequency = new();
        foreach(int num in nums)
            frequency[num] = frequency.GetValueOrDefault(num) + 1;

        PriorityQueue<int, int> heap = new();

        foreach (var item in frequency)
        {
            heap.Enqueue(item.Key, item.Value);
            if (heap.Count > k)
                heap.Dequeue();
        }

        int[] result = new int[k];
        for (int i = 0; i<k; i++)
        {
            result[i] = heap.Dequeue();
        }

        return result;
    }
}