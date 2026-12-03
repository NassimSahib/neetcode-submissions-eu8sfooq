public class Solution {
    public int MaxProduct(int[] nums) {
        int maxProduct = nums.Max();

        int currMin = 1;
        int currMax = 1;

        foreach (int n in nums)
        {
            if (n == 0)
            {
                currMin = 1;
                currMax = 1;
                continue;
            }

            int tmp = currMax * n;
            
            currMax = Math.Max(currMax * n, currMin * n);
            currMax = Math.Max(currMax, n);

            currMin = Math.Min(tmp, currMin * n);
            currMin = Math.Min(currMin, n);

            maxProduct = Math.Max(currMax, maxProduct);
        }
        return maxProduct;
    }
}
