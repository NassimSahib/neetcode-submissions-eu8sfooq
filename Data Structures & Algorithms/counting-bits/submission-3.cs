public class Solution {
    public int[] CountBits(int n) {
        int[] res = new int[n + 1];

        for (int i = 0; i <= n; i++)
        {
            int tempN = i;
            int count = 0;
            while (tempN != 0)
            {
                count += tempN & 1;
                tempN >>= 1;
            }
            res[i] = count;
 
        }
        
        return res;
    }
}
