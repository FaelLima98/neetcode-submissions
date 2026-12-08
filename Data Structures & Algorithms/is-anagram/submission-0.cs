public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;

       int[] countingArray = new int[128];

       for (int i = 0; i < s.Length; i++)
       {
            countingArray[s[i] - '\0'] += 1;
            countingArray[t[i] - '\0'] -= 1;
       }

       return countingArray.Max() == 0;
    }
}
