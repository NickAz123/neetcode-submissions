public class Solution {
    public void SortColors(int[] nums) {
        //reverse bubble sort

        //loop through the top going backwards
        //inner loop starting from the end, with the end being len + i + 1
        int len = nums.Length;
        for(int i = 0; i < len - 1; i++){
            for(int j = 0; j < len - i - 1; j++){
                if(nums[j] > nums[j+1]){
                    int temp = nums[j+1];
                    nums[j+1] = nums[j];
                    nums[j] = temp;
                }
            }
        }
    }
}