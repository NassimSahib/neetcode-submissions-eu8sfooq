public class Solution {
    public int LengthOfLIS(int[] nums) {
        int[] res = new int[nums.Length + 1];

        Array.Fill(res, 1);

        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = 0; j < i; j++)
            {
                if (nums[j] < nums[i])
                {
                    res[i] = Math.Max(res[i], 1 + res[j]);
                }
            }
        }

        return res.Max();

    }
}
