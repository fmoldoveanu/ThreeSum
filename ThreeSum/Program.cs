using System;
using System.Collections.Generic;

class Solution
{
    
    public static  List<List<int>> ThreeSum(int[] nums)
    {
        List<List<int>> result = new List<List<int>>();
        if (nums.Length < 3)
            return result;
        Array.Sort(nums);

        for (int i = 0; i < nums.Length - 2; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1])
                continue; // Skip duplicate elements
            int left = i + 1;
            int right = nums.Length - 1;
            while (left < right)
            {
                int sum = nums[i] + nums[left] + nums[right];
                if (sum == 0)
                {
                    result.Add(new List<int> { nums[i], nums[left], nums[right] });
                    while (left < right && nums[left] == nums[left + 1])
                        left++; // Skip duplicates
                    while (left < right && nums[right] == nums[right - 1])
                        right--; // Skip duplicates
                    left++;
                    right--;
                }
                else if (sum < 0)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }
        }
        
        // if (nums.Length < 3)
            //     return result;

            // for (int i = 0; i < nums.Length - 2; i++)
            // {
            //     for (int j = i + 1; j < nums.Length - 1; j++)
            //     {
            //         for (int k = j + 1; k < nums.Length; k++)
            //         {
            //             if (nums[i] + nums[j] + nums[k] == 0) 
            //             {
            //                 List<int> triplet = new List<int> { nums[i], nums[j], nums[k] };
            //                 triplet.Sort();
            //                 if (!result.Exists(t => t[0] == triplet[0] && t[1] == triplet[1] && t[2] == triplet[2]))
            //                 {
            //                     result.Add(triplet);
            //                 }
            //             }   
            //         }       
            //     }
            // }

            return result;
    }
    public static int Main(string[] args)
    {
        int[] nums = { -2, 0, 2, -2, 1, -1 };

        List<List<int>> result = ThreeSum(nums);
        foreach (var triplet in result)
        {
            Console.WriteLine($"[{string.Join(", ", triplet)}]");
        }


        return 0;
    }
}