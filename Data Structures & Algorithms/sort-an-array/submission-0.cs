public class Solution {
    public int[] SortArray(int[] nums) {
        int len = nums.Length;

        for(int i = 0; i < len; i++){
            for(int j = 0; j < len - i - 1; j++){
                if(nums[j] > nums[j+1]){
                    int temp = nums[j+1];
                    nums[j + 1] = nums[j];
                    nums[j] = temp;
                }
            }
        }

        return nums;
    }
}