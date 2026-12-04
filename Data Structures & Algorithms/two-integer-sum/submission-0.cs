public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> dictionary = new();
        for (int i = 0; i<nums.Length; i++)
        {
            int x = target - nums[i];
            if (dictionary.ContainsKey(x))
               return new int[] {dictionary[x], i};
               
            dictionary[nums[i]] = i;
        }

        return new int[] {};
    }
}