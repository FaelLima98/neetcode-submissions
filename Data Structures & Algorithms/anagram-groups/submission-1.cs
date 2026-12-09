public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        int n = strs.Length;
        Dictionary<string, List<string>> countingAnagrams = [];    
        Span<char> count = stackalloc char[26];        

        for (int i = 0; i < n; i++)
        {    
            count.Clear();

            for (int j = 0; j < strs[i].Length; j++)
            {
                count[strs[i][j] - 'a']++;
            }

            string key = new(count);

            if (!countingAnagrams.TryGetValue(key, out var groupedAnagrams))
            {
                countingAnagrams[key] = groupedAnagrams = [];
            }

            groupedAnagrams.Add(strs[i]);
        }

        return [.. countingAnagrams.Values];
    }
}
