public class Solution {

    public List<List<int>> CombinationSum(int[] nums, int target) {
        var result = new List<List<int>>(){};
        var path = new List<int>(){};

        this.BackTrack(result, path, 0,0, nums, target);
        
        return result;
    }

    public void BackTrack(List<List<int>> result, List<int> path, int startIndex,int currentSum, int[]nums, int target)
    {
        if(currentSum == target){
            result.Add(new List<int>(path));
            return;
        }

        if(currentSum > target || startIndex >= nums.Length)
        {
            return;
        }

        for(var i = startIndex; i < nums.Length; i++)
        {
            path.Add(nums[i]);
            this.BackTrack(result, path, i ,currentSum + nums[i], nums, target);
            path.RemoveAt(path.Count - 1);
        }
    }
}
