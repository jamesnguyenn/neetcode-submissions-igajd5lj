public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) {
        var result = new List<List<int>>();
        var path = new List<int>();
        this.Backtrack(result, path, 0, 0, nums, target);
        return result;
    }
    public void Backtrack(List<List<int>> result, List<int> path, int currentSum, int startIndex,
                          int[] nums, int target) {
        if (currentSum == target) {
            result.Add(new List<int>(path));
        };
        if (currentSum > target || startIndex >= nums.Length) {
            return;
        }

        for(var i = startIndex; i < nums.Length; i++)
        {
            //Choice 
            path.Add(nums[i]);
            //Do it
            this.Backtrack(result, path, nums[i] + currentSum, i, nums, target);
            //Remove
            path.RemoveAt(path.Count - 1);
        }
    }
}
