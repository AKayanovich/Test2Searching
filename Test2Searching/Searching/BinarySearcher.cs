namespace Test2Searching.Searching;

static class BinarySearcher
{
    public static int Search(int[] array, int target, SearchCounter? counter = null)
    {
        int low = 0;
        int high = array.Length - 1;
        while (low <= high)
        {
            int middle = low + ((high - low) / 2);
            counter?.AddBinaryComparison();
            if (target == array[middle])
            {
                return middle;
            }

            if (target < array[middle])
            {
                high = middle - 1;
            }
            else
            {
                low = middle + 1;
            }
        }

        return -1;
    }
}
