public class Solution {
    public int MaxProfit(int[] prices) {
        int maxProfit = 0;
        int localMin = prices[0];

        for (int i = 0; i < prices.Length; i++)
        {
            maxProfit = Math.Max(prices[i] - localMin, maxProfit);

            if (prices[i] < localMin)
            {
                localMin = prices[i];
            }
        }

        return maxProfit;
    }
}
