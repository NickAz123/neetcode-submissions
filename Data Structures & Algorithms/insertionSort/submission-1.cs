// Definition for a pair
// public class Pair {
//     public int Key;
//     public string Value;
//
//     public Pair(int key, string value) {
//         Key = key;
//         Value = value;
//     }
// }
public class Solution {
    public List<List<Pair>> InsertionSort(List<Pair> pairs) {
        List<List<Pair>> result = new List<List<Pair>>();

        if(pairs.Count == 0){
            return result;
        }        
        
        result.Add(pairs);
        
        for(int i = 1; i < pairs.Count; i++){
            int left = i - 1;
            int right = i;
            
            List<Pair> row = new List<Pair>(result[i - 1]);

            while(left >= 0){
                if(row[left].Key > row[right].Key){
                    var tempL = row[left];
                    var tempR = row[right];

                    row[right] = tempL;
                    row[left] = tempR;

                } 
                left--;
                right--;
            }
            
            result.Add(row);   

        }

        return result;
    }
}
