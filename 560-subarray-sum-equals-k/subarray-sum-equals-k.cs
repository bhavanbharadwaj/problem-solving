public class Solution {
    public int SubarraySum(int[] nums, int k) 
    {
        Dictionary<int, int> map = new()
        {
            {0, 1}
        };
        int count = 0;
        int curr_sum = 0;

        foreach(int num in nums)
        {
            curr_sum += num;
            if (map.ContainsKey(curr_sum - k))
            {
                count = count + map[curr_sum - k];
            }

            map[curr_sum] = map.GetValueOrDefault(curr_sum, 0) + 1; 
        }

        return count;
    }
}