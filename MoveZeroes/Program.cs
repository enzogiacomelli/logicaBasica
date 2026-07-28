/*
Given an integer array nums, move all 0's to the end of it while maintaining the relative order of the non-zero elements.

Note that you must do this in-place without making a copy of the array.

Example 1:

Input: nums = [0,1,0,3,12]
Output: [1,3,12,0,0]
*/

int tam = 6;
int[] nums = new int[tam];

for (int i = 0; i < tam; i++)
{
    nums[i] = Convert.ToInt32(Console.ReadLine());
}

for (int j = 0; j < tam; j++)
{
    for (int i = 0; i < tam; i++)
    {
        if (i == 0)
        {
            if (nums[i] == 0)
            {
                int a = nums[1];
                nums[1] = nums[0];
                nums[0] = a;
            }
        }
        if (i == tam-2)
        {
            if (nums[i] == 0)
            {
                int a = nums[tam-2];
                nums[tam-2] = nums[tam-1];
                nums[tam-1] = a;
            }
        }
        if (i > 0 && i < tam-2)
        {
            if (nums[i] == 0)
            {
                int a = nums[i + 1];
                nums[i + 1] = nums[i];
                nums[i] = a;
            }
        }
    }
}

for (int i = 0; i < tam; i++)
{
    Console.Write((nums[i]).ToString());
}

Console.Read();
