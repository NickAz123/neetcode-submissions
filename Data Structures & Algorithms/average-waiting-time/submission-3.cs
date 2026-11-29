public class Solution {
    public double AverageWaitingTime(int[][] customers) {
        //declare current time
        //Go through customers array

        //set new current time to currenttime + prep
        //current time - customer arrival time
        //add to total
        

        //return total /customers.Length

        int currentTime = 0;
        double totalTime = 0;

        for(int i = 0; i < customers.Length; i++){

            if(currentTime == 0){
                currentTime = customers[i][0];
            }

            if(currentTime < customers[i][0]){
                currentTime = customers[i][0];
            }

            currentTime += customers[i][1];
            int waitTime = currentTime  - customers[i][0];
            totalTime += waitTime;
        }

        Console.WriteLine(totalTime + "|" + customers.Length);

        return ((double)totalTime / customers.Length);
        
    }
}