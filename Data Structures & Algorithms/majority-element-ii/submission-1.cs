public class Solution {
    public List<int> MajorityElement(int[] nums) {
        int counter = nums.Length / 3;
        Dictionary<int, int> counters = new();
        HashSet<int> exclude = new();
        List<int> results = new();

        for(int i = 0; i < nums.Length; i++){
            
            int val = nums[i];

            if(exclude.Contains(val)){
                continue;
            }

            if(counters.ContainsKey(val)){
                counters[val] += 1;
            } else {
                counters[val] = 1;
            }

            if(counters[val] > counter){
                results.Add(val);
                exclude.Add(val);
            }

        }

        return results;
    }
}