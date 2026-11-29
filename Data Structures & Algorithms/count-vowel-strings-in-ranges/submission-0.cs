public class Solution {
    public int[] VowelStrings(string[] words, int[][] queries) {
        //create hashset of vowels

        //for each query
        //set start and end of loop from query values
        //loop through the words array at query indexes
        //if last and first index of the string starts with a vowel, add counter
        //set result to counter value;
        //return result int[];

        HashSet<char> vowels = new HashSet<char>{'a', 'e', 'i', 'o', 'u'};
        int[] results = new int[queries.Length];

        for(int i = 0; i < queries.Length; i++){
            int left = queries[i][0];
            int right = queries[i][1];
            int counter = 0;

            for(int j = left; j <= right ; j++){
                if(vowels.Contains(words[j][0]) && vowels.Contains(words[j][words[j].Length - 1])){
                    counter++;
                }
            }

            results[i] = counter;
        }

        return results;
    }
}