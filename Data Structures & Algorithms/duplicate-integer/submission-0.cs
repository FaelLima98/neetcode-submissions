public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> numbers = [];
        bool hasDuplicate = false;

        for (int i = 0; i < nums.Length; i++)
        {
            if (!numbers.Add(nums[i]))
            {
                hasDuplicate = true; 
                break;
            }
        } 

        return hasDuplicate;
    }
}