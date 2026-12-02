public class Solution {
    public int MaxArea(int[] heights) {
        int l = 0;
        int r = heights.Length - 1;
        int maxArea = 0;

        while (l <= r)
        {
            int currArea = (r - l) * Math.Min(heights[l], heights[r]);
            maxArea = Math.Max(currArea, maxArea);

            if (heights[l] < heights[r])
            {
                l++;
            }
            else {
                r--;
            }
        }

        return maxArea;
    }
}
