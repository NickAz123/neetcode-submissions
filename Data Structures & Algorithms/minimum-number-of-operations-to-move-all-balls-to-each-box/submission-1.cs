public class Solution {
    public int[] MinOperations(string boxes) {
        int[] result = new int[boxes.Length];

        for(int i = 0; i < boxes.Length; i++){
            int moves = 0;

            for(int j = 0; j < boxes.Length; j++){
                if(i == j){
                    continue;
                }

                if(boxes[j] == '1'){
                    moves += Math.Abs(j - i);
                }
            }

            result[i] = moves;
        }
        return result;
    }
}