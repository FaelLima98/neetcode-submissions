public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        int n = strs.Length;
        Dictionary<string, List<string>> countingAnagrams = [];            

        for (int i = 0; i < n; i++)
        {    
            int[] charCountArray = new int[26];

            for (int j = 0; j < strs[i].Length; j++)
            {
                charCountArray[strs[i][j] - 'a'] += 1;
            }

            string key = string.Join(",", charCountArray);

            if (countingAnagrams.TryGetValue(key, out var groupedAnagrams))
            {
                groupedAnagrams.Add(strs[i]);
                continue;
            }

            countingAnagrams.Add(key, [strs[i]]);
        }

        return [.. countingAnagrams.Values];
    }
}
