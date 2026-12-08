public class Solution {
    public int[][] HighFive(int[][] items) 
    {
        Dictionary<int, PriorityQueue<int, int>> map = new();
        foreach(var item in items)
        {
            if (!map.TryGetValue(item[0], out var pq))
            {
                pq = new PriorityQueue<int, int>();
                map[item[0]] = pq;
            }
            
            pq.Enqueue(item[1], item[1]);

            if (pq.Count > 5)
               pq.Dequeue();
        }  

        List<int[]> result = new();

        foreach (var item in map)
        {
            int sum = 0;

            foreach (var score in item.Value.UnorderedItems)
                sum += score.Element;
            
            result.Add(new int[] {item.Key, sum/5});
        }

        return result.OrderBy(x => x[0]).ToArray();
    }
}