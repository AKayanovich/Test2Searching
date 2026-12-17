namespace Test2Searching.Searching;

// Счётчик сравнений ключа x с элементами массива.
// Одно трёхзначное сравнение x с a[i] считается одной операцией.
sealed class SearchCounter
{
    public long Comparisons { get; private set; }

    public long InterpolationComparisons { get; private set; }

    public long BinaryComparisons { get; private set; }

    // Размер области, при котором гибрид перешёл к бинарному поиску (null — не переходил).
    public int? SwitchSize { get; internal set; }

    public void AddComparison()
    {
        Comparisons++;
    }

    public void AddInterpolationComparison()
    {
        Comparisons++;
        InterpolationComparisons++;
    }

    public void AddBinaryComparison()
    {
        Comparisons++;
        BinaryComparisons++;
    }
}
