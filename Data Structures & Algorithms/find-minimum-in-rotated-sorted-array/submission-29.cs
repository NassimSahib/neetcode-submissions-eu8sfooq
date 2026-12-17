public class Solution {
    public int FindMin(int[] nums) {
        int min = nums[0];
        int l = 0;
        int r = nums.Length - 1;

        while (l <= r)
        {
            int m = (l + r) / 2;
            min = Math.Min(nums[m], min);

            if (nums[l] < nums[r])
            {
                if (nums[m] < nums[l])
                {
                    l = m + 1;
                }
                else
                {
                    r = m - 1;
                }
            }
            else 
            {
                if (nums[m] > nums[r])
                {
                    l = m + 1;
                }
                else
                {
                    r = m - 1;
                }
            }
        }

        return min;
    }
}
