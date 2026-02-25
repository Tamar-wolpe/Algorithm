#region 1

int[] nums = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };
int currentSum = nums[0];
int maxSoFar = nums[0];

int start = 0;
int end = 0;
int tempStart = 0;

for (int i = 1; i < nums.Length; i++)
{
    if (nums[i] > currentSum + nums[i])
    {
        currentSum = nums[i];
        tempStart = i;
    }
    else
    {
        currentSum += nums[i];
    }

    if (currentSum > maxSoFar)
    {
        maxSoFar = currentSum;
        start = tempStart;
        end = i;
    }
}

//Console.WriteLine("Maximum Sum: " + maxSoFar);
//Console.Write("The Subarray is: [ ");
//for (int i = start; i <= end; i++)
//{
//    Console.Write(nums[i] + (i == end ? "" : ", "));
//}
//Console.WriteLine(" ]");

#endregion

#region 2

// המימוש נמצא במחלקת SmartArray

#endregion

#region 3

static int MinElementsToRemove(int[] nums)
{
    if (nums == null || nums.Length == 0) 
        return 0;

    List<int> tails = new List<int>();

    foreach (int x in nums)
    {
        int pos = UpperBound(tails, x);
        if (pos == tails.Count)
            tails.Add(x);
        else
            tails[pos] = x;
    }

    return nums.Length - tails.Count;
}

static int UpperBound(List<int> list, int target)
{
    int low = 0;
    int high = list.Count;

    while (low < high)
    {
        int mid = low + (high - low) / 2;
        if (list[mid] <= target)
            low = mid + 1;
        else
            high = mid;
        
    }
    return low;
}

int[] numbers = { 1, 2, 3, 4, 5, 2, 3, 1, 6, 9, 7, 8 };
//int toRemove = MinElementsToRemove(numbers);
//Console.WriteLine("Minimum elements to remove: " + toRemove);
#endregion

#region 4

static int CountSubarraysWithSumX(int[] nums, int X)
{
    Dictionary<int, int> prefixSums = new Dictionary<int, int>();
    prefixSums[0] = 1;
    int currentSum = 0;
    int count = 0;

    foreach (int num in nums)
    {
        currentSum += num;

        if (prefixSums.ContainsKey(currentSum - X))
        {
            count += prefixSums[currentSum - X];
        }

        if (prefixSums.ContainsKey(currentSum))
            prefixSums[currentSum]++;
        else
            prefixSums[currentSum] = 1;
    }

    return count;
}

int[] numbers2 = { 1, 1, 1 };
int X = 2;
//Console.WriteLine("Number of subarrays: " + CountSubarraysWithSumX(numbers2, X));

#endregion

#region 5

static int GetMinEggs(int n, int t, int s)
{
    return Math.Max(n - s, n - t) + 1;
}

int N = 10; // ביצים
int T = 8;  // ביצים עם צעצוע
int S = 7;  // ביצים עם מדבקה
int result = GetMinEggs(N, T, S);
//Console.WriteLine("Minimum eggs to take: " + result);

#endregion