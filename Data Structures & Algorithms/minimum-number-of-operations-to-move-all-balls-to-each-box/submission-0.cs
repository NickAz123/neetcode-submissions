public class Solution {
    public int[] MinOperations(string boxes) {
        int[] result = new int[boxes.Length];

        //initiate loop for indexex in boxes
        //initiate another loop j to scan through from beginning of boxes
        //if 1 is detected, calculate distance between i and j (abs)
        //add to a counter
        //when end of j, add that counter to the ith element in the result array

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