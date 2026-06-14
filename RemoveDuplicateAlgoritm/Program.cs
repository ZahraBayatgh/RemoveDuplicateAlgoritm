
int[] nums = [2, 2, 3, 3, 4, 4, 4, 5, 5,6];

int lastUniqueIndex = 0;
for (int i = 1;i<nums.Length;i++)
{
	if (nums[lastUniqueIndex] != nums[i])
	{
		nums[lastUniqueIndex+1] = nums[i];
		lastUniqueIndex++;

    }
}

Console.WriteLine($"LastUniqueIndex:{lastUniqueIndex + 1} ");