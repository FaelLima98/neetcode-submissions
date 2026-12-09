public class Solution {
    public int[] TwoSum(int[] nums, int target) {
      int n = nums.Length;
        Dictionary<int, int> seen = [];

        for (int i = 0; i < n; i++)
        {
            int diff = target - nums[i];

            if (seen.TryGetValue(diff, out int j))
                return [j, i];

            seen[nums[i]] = i;
        }

        return [0, 0];
    }
}
