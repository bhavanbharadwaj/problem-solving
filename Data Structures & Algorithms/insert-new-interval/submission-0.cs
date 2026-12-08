public class Solution {
    public int[][] Insert(int[][] intervals, int[] newInterval) 
    {
        List<int[]> result = intervals.ToList();
        result.Add(newInterval);
        intervals = result.ToArray();

        Array.Sort(intervals, (a,b) => a[0].CompareTo(b[0]));

        result = new List<int[]>();
        result.Add(intervals[0]);

        for(int i=1; i<intervals.Length; i++)
        {
            int[] last = result[result.Count - 1];
            if (last[1] >= intervals[i][0])
            {
                last[1] = Math.Max(last[1], intervals[i][1]);
                continue;
            }

            result.Add(intervals[i]);
        }

        return result.ToArray();
    }
}
