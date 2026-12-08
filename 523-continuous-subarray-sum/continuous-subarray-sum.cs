
public class Solution {
    public bool CheckSubarraySum(int[] nums, int k) 
    {
        Dictionary<int, int> remainderIndex = new();
        remainderIndex[0] = -1;

        int currSum = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            currSum += nums[i];

            int remainder = currSum % k;

            if (remainderIndex.TryGetValue(remainder, out int prevIndex))
            {
                if (i - prevIndex >= 2)
                    return true;
            }
            else
            {
                remainderIndex[remainder] = i;
            }
        }

        return false;
    }
}
