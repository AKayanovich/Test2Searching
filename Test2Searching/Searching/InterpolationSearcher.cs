namespace Test2Searching.Searching;

// Результат одного шага интерполяции.
// FoundIndex == null — поиск продолжается на отрезке [Low, High].
readonly record struct InterpolationStep(int? FoundIndex, int Low, int High);

static class InterpolationSearcher
{
    public static int Search(int[] array, int target, SearchCounter? counter = null)
    {
        int low = 0;
        int high = array.Length - 1;
        Action? onComparison = counter is null ? null : counter.AddInterpolationComparison;
        while (low <= high)
        {
            InterpolationStep step = Step(array, target, low, high, onComparison);
            if (step.FoundIndex is int index)
            {
                return index;
            }

            low = step.Low;
            high = step.High;
        }

        return -1;
    }

    // Один шаг: позиция оценивается линейной пропорцией значений.
    // Если все значения на отрезке равны, сужать область бессмысленно.
    internal static InterpolationStep Step(
        int[] array,
        int target,
        int low,
        int high,
        Action? onComparison)
    {
        if (array[low] == array[high])
        {
            onComparison?.Invoke();
            return new InterpolationStep(target == array[low] ? low : -1, low, high);
        }

        long offset = ((long)target - array[low]) * (high - low) / ((long)array[high] - array[low]);
        int position = low + (int)Math.Clamp(offset, 0L, high - low);
        onComparison?.Invoke();
        if (target == array[position])
        {
            return new InterpolationStep(position, low, high);
        }

        return target < array[position]
            ? new InterpolationStep(null, low, position - 1)
            : new InterpolationStep(null, position + 1, high);
    }
}
