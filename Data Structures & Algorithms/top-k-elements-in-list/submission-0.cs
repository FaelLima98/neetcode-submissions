public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        int n = nums.Length;
        Dictionary<int, int> countUniques = [];

        for (int i = 0; i < n; i++) {
            countUniques[nums[i]] = countUniques.GetValueOrDefault(nums[i]) + 1;
        }

        return countUniques
                .OrderByDescending(c => c.Value)
                .Take(k)
                .OrderBy(c => c.Key)
                .Select(c => c.Key)
                .ToArray();
    }
}
