namespace Test2Searching.Searching;

static class HybridSearcher
{
    // Интерполяция выполняется, пока размер области >= N/2; затем — бинарный поиск.
    public static int Search(int[] array, int target, SearchCounter? counter = null)
    {
        int length = array.Length;
        int low = 0;
        int high = length - 1;
        if (counter is not null)
        {
            counter.SwitchSize = null;
        }

        Action? onInterpolationComparison = counter is null ? null : counter.AddInterpolationComparison;
        while (low <= high && (high - low + 1) * 2L >= length)
        {
            InterpolationStep step = InterpolationSearcher.Step(array, target, low, high, onInterpolationComparison);
            if (step.FoundIndex is int index)
            {
                return index;
            }

            low = step.Low;
            high = step.High;
        }

        if (low > high)
        {
            return -1;
        }

        if (counter is not null)
        {
            counter.SwitchSize = high - low + 1;
        }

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
