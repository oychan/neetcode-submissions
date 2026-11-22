public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int[] returnNumbers = new int[2];
        int left = 0;
        int right = numbers.Length - 1;
        int sum = 0;

        while (left < right)
        {
            sum = numbers[left] + numbers[right];

            if (sum == target)
            {
                returnNumbers[0] = left + 1;
                returnNumbers[1] = right + 1;
                return returnNumbers;
            }
            else if(sum < target)
            {
                left++;
            }
            else if(sum>target)
            {
                right--;
            }
        }

        return returnNumbers;
    }
}
