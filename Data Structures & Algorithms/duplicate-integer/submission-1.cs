public class Solution {
    public bool hasDuplicate(int[] nums) {
        int number=0;
        for(int i=0;i<nums.Length;i++)
        {
            for(int j=i+1;j<nums.Length;j++)
            {
                 if(nums[i]==nums[j])
                 number++;

            }
        }

        if(number >=1)
        {
            return true;
        }

        else
        return false;
        
    }
}