public class Solution {
    public int[] CountBits(int n) {
        int[] res = new int[n+1];

        for (int i = 0; i <= n; i++)
        {
            int count = 0;
            int curr = i;
            while (curr != 0)
            {
                count += curr & 1;
                curr >>= 1;
            }
            res[i] = count;
        }

        return res;


    }
}
