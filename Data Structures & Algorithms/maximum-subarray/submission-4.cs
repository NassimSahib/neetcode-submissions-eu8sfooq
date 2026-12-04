public class Solution {
    public int MaxSubArray(int[] nums) {
        int maxSub = nums[0];
        int currSub = 0;

        foreach (int n in nums)
        {
            if (currSub < 0)
            {
                currSub = 0;
            }

            currSub += n;

            maxSub = Math.Max(currSub, maxSub);
        }

        return maxSub;
    }
}
