using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };

        var result = GroupAnagrams(words);

        // Print output
        foreach (var group in result)
        {
            Console.WriteLine("[{0}]", string.Join(", ", group));
        }
    }

    public static IList<IList<string>> GroupAnagrams(string[] strs)
    {
        Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();

        foreach (var word in strs)
        {
            // Sort characters to form a key
            char[] chars = word.ToCharArray();
            Array.Sort(chars);
            string key = new string(chars);

            // Add to dictionary
            if (!map.ContainsKey(key))
                map[key] = new List<string>();

            map[key].Add(word);
        }

        // Return grouped values
        return map.Values.ToList<IList<string>>();
    }
}