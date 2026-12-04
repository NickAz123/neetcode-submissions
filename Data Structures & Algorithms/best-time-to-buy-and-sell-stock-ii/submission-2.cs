public class Solution {
    public int MaxProfit(int[] prices) {
        //set two counters

        int i = 0;
        int j = 1;
        int max = 0;

        while(j < prices.Length){
            //if j < i, both ++
            if(prices[j] <= prices[i]){
                j++;
                i++;
            }
            else {
                int priceMax = prices[j] - prices[i];

                if(j + 1 < prices.Length){
                    j++;
                    while(j < prices.Length && (prices[j] - prices[i]) > priceMax){
                        priceMax = prices[j] - prices[i];
                        j++;
                    }
                }
                max += priceMax;
                i = j;
                j++;
            }

        }

        return max;
    }
}