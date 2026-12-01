public class Solution {
    public int NumberOfSubarrays(int[] nums, int k) {
        int n = nums.Length;
        Dictionary<int, int> map = new Dictionary<int, int>();
        int ans = 0;
        map[0] = 1;
        int oddCount = 0;
        for(int i = 0; i<n; i++){
            if(nums[i]%2!=0) oddCount++;
            if(map.ContainsKey(oddCount-k)){
                ans+=map[oddCount-k];
            }
            if(map.ContainsKey(oddCount)){
                map[oddCount]+=1;
            }else{
                map[oddCount] = 1;
            }
        }
        return ans;
    }
}