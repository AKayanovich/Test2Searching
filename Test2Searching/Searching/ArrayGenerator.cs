namespace Test2Searching.Searching;

static class ArrayGenerator
{
    private const int SequenceCount = 50;
    private const int SequenceLength = 20;
    private const int MaximumStartValue = 5;
    private const double GrowthFactor = 2.7;

    public static int[] GenerateSorted(int length, int maxValue)
    {
        int[] array = new int[length];
        for (int i = 0; i < length; i++)
        {
            array[i] = Random.Shared.Next(0, maxValue + 1);
        }

        Array.Sort(array);
        return array;
    }

    public static int[] GenerateExponential()
    {
        int[] array = new int[SequenceCount * SequenceLength];
        int index = 0;
        for (int sequence = 0; sequence < SequenceCount; sequence++)
        {
            int value = Random.Shared.Next(1, MaximumStartValue + 1);
            array[index++] = value;
            for (int position = 1; position < SequenceLength; position++)
            {
                value = (int)Math.Round(value * GrowthFactor, MidpointRounding.AwayFromZero)
                    + Random.Shared.Next(0, 10);
                array[index++] = value;
            }
        }

        Array.Sort(array);
        return array;
    }
}
