public class Solution {
    public int FindMin(int[] nums) {
        int res = nums[0];

        int l = 0;
        int r = nums.Length - 1;

        while (l <= r)
        {
            int m = (l + r) / 2;
            if (nums[m] < res)
            {
                res = nums[m];
            }

            if ( nums[m] > nums[r])
            {
                l = m + 1;
            }
            else {
                r = m - 1;
            }

            
        }

        return res;
    }
}
