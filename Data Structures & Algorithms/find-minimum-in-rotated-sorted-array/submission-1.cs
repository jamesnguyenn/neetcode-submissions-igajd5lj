public class Solution {
    public int FindMin(int[] nums) {
        var min = int.MaxValue;

        foreach(var num in nums)
        {
            if(num < min) min  = num;
        }
        return min;
    }
}
