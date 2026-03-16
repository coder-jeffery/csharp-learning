// See https://aka.ms/new-console-template for more information

// Console.WriteLine("Hello, World!");

namespace TeseCase01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            
            int[] nums = { 2, 7, 11, 15 };
            int target = 9;
            var result = TwoSum(nums, target);
            Console.WriteLine(TwoSum(nums, target));
        }
        
        public static int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> numMap = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];
                if (numMap.ContainsKey(complement))
                {
                    return new int[] { numMap[complement], i };
                }

                // 避免重复键，面试需说明：题目保证唯一解，无需处理重复
                if (!numMap.ContainsKey(nums[i]))
                {
                    numMap.Add(nums[i], i);
                }
            }

            return new int[0]; // 无结果
        }
    }
}






