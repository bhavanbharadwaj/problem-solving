public class Solution {
    public int TwoSumLessThanK(int[] nums, int k) {
        int n = nums.Length;
        List<List<int>> nums2 = new();

        for(int i = 0; i<n; i++)
        {
            List<int> lst = new List<int>() {nums[i], i};
            nums2.Add(lst);
        }
               
        nums2.Sort((a,b) => a[0].CompareTo(b[0]));

        int left = 0;
        int right = n-1;
        int answer = -1;

        while (left < right)
        {
            int sum = nums2[left][0] + nums2[right][0];
            if (sum >= k)
            {
                right--;
                continue;
            }

            if (sum < k)
            {
                answer = Math.Max(answer, sum);
                left++;
            }
        }
        
        return answer;
    }
}