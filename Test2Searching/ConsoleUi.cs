using System.Globalization;
using Test2Searching.Searching;

namespace Test2Searching;

internal static class ConsoleUi
{
    private const int SmallArrayLimit = 20;
    private const int MaxTreeNodes = 64;
    private const int SeriesMissCount = 1000;
    private const int MinMenuChoice = 0;
    private const int MaxMenuChoice = 4;

    public static void Run()
    {
        try
        {
            RunMenu();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
        }
    }

    private static void RunMenu()
    {
        bool running = true;
        while (running)
        {
            PrintMenu();
            int choice = ConsoleInput.ReadInt("Выберите задание (0-4): ", MinMenuChoice, MaxMenuChoice);
            switch (choice)
            {
                case 0:
                    running = false;
                    break;
                case 1:
                    RunTask1A();
                    break;
                case 2:
                    RunTask1B();
                    break;
                case 3:
                    RunTask2();
                    break;
                case 4:
                    RunTask3();
                    break;
                default:
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Выберите задание:");
        Console.WriteLine("1 - Задание 1а: бинарный и интерполяционный поиск");
        Console.WriteLine("2 - Задание 1б: фибоначчиев и гибридный поиск");
        Console.WriteLine("3 - Задание 2: BST, обходы, k-й минимум и балансировка");
        Console.WriteLine("4 - Задание 3: наименьший общий предок (LCA)");
        Console.WriteLine("0 - Выход");
    }

    private static void RunTask1A()
    {
        Console.WriteLine("Задание 1а: Бинарный и интерполяционный поиск");
        int length = ConsoleInput.ReadPositiveInt("Введите N (длина массива): ");
        int maxValue = ConsoleInput.ReadMaxValue("Введите M (максимальное значение): ");
        int target = ConsoleInput.ReadInt("Введите x (искомое число): ", int.MinValue, int.MaxValue);
        int[] array = ArrayGenerator.GenerateSorted(length, maxValue);
        if (length <= SmallArrayLimit)
        {
            Console.WriteLine($"Отсортированный массив: {string.Join(", ", array)}");
        }

        SearchCounter binaryCounter = new();
        SearchCounter interpolationCounter = new();
        int binaryIndex = BinarySearcher.Search(array, target, binaryCounter);
        int interpolationIndex = InterpolationSearcher.Search(array, target, interpolationCounter);

        Console.WriteLine($"Бинарный поиск: {DescribeSearchResult(array, target, binaryIndex)}; сравнений: {binaryCounter.Comparisons}.");
        Console.WriteLine($"Интерполяционный поиск: {DescribeSearchResult(array, target, interpolationIndex)}; сравнений: {interpolationCounter.Comparisons}.");
        string verdict = BuildComparisonVerdict(
            interpolationCounter.Comparisons,
            binaryCounter.Comparisons,
            "Интерполяционный поиск",
            "Бинарный поиск");
        Console.WriteLine($"x = {target}. {verdict}");
    }

    private static void RunTask1B()
    {
        Console.WriteLine("Задание 1б: Фибоначчиев и гибридный поиск");
        int[] array = ArrayGenerator.GenerateExponential();
        Console.WriteLine($"Сгенерирован отсортированный массив из {array.Length} элементов (50 последовательностей × 20 чисел, рост ≈ 2,7, отклонение +0..9).");
        Console.WriteLine($"Минимум: {array[0]}, максимум: {array[^1]}.");

        int target = ConsoleInput.ReadInt("Введите x (искомое число): ", int.MinValue, int.MaxValue);
        SearchCounter fibonacciCounter = new();
        SearchCounter hybridCounter = new();
        int fibonacciIndex = FibonacciSearcher.Search(array, target, fibonacciCounter);
        int hybridIndex = HybridSearcher.Search(array, target, hybridCounter);

        Console.WriteLine($"Фибоначчиев поиск: {DescribeSearchResult(array, target, fibonacciIndex)}; сравнений: {fibonacciCounter.Comparisons}.");
        Console.WriteLine($"Гибридный поиск: {DescribeSearchResult(array, target, hybridIndex)}; сравнений: {hybridCounter.Comparisons}.");
        Console.WriteLine($"Гибрид: интерполяция — {hybridCounter.InterpolationComparisons} сравн., бинарный — {hybridCounter.BinaryComparisons} сравн.; {DescribeHybridStage(hybridCounter, array.Length, hybridIndex >= 0)}.");
        if ((fibonacciIndex < 0) != (hybridIndex < 0))
        {
            Console.WriteLine("Внимание: результаты алгоритмов различаются!");
        }

        string verdict = BuildComparisonVerdict(
            fibonacciCounter.Comparisons,
            hybridCounter.Comparisons,
            "Фибоначчиев поиск",
            "Гибридный поиск");
        Console.WriteLine($"x = {target}. {verdict}");
        PrintExponentialSeries(array);
    }

    private static void RunTask2()
    {
        Console.WriteLine("Задание 2: BST, обходы, k-й минимум и балансировка");
        int[] keys = ReadTreeSequence("Введите последовательность целых положительных чисел (через пробел или запятую): ");
        BinarySearchTree tree = new(keys);
        Console.WriteLine($"Построено узлов: {tree.Count}, высота: {tree.Height}, AVL-баланс: {(tree.IsAvlBalanced ? "да" : "нет")}.");
        Console.WriteLine("Исходное дерево:");
        Console.WriteLine(TreeAsciiRenderer.Render(tree.Root));

        Console.WriteLine($"Обход по возрастанию: {string.Join(", ", tree.Traverse())}");
        Console.WriteLine($"Обход по убыванию: {string.Join(", ", tree.Traverse(descending: true))}");

        int k = ConsoleInput.ReadInt($"Введите k (1..{tree.Count}) для поиска k-го минимума: ", 1, tree.Count);
        BstNode kth = tree.FindKthMin(k)!;
        Console.WriteLine($"{k}-й минимальный ключ: {kth.Key}");

        int heightBefore = tree.Height;
        List<BalanceStep> steps = tree.BalanceSteps();
        int rotations = steps.Count(step => step.Kind == BalanceStepKind.Rotate);
        Console.WriteLine();
        Console.WriteLine("Балансировка (ASCII-визуализация выбора медиан и поворотов):");
        for (int i = 0; i < steps.Count; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"Шаг {i + 1}/{steps.Count}. {steps[i].Description}");
            Console.WriteLine(steps[i].Tree);
        }

        Console.WriteLine();
        Console.WriteLine($"Балансировка завершена: высота {heightBefore} → {tree.Height}, поворотов: {rotations}, AVL-баланс: {(tree.IsAvlBalanced ? "да" : "нет")}.");
    }

    private static void RunTask3()
    {
        Console.WriteLine("Задание 3: Наименьший общий предок (LCA)");
        int[] keys = ReadTreeSequence("Введите последовательность для BST (через пробел или запятую): ");
        BinarySearchTree tree = new(keys);
        Console.WriteLine($"Построено узлов: {tree.Count}, высота: {tree.Height}.");
        Console.WriteLine("Дерево:");
        Console.WriteLine(TreeAsciiRenderer.Render(tree.Root));
        Console.WriteLine($"Доступные вершины: {string.Join(", ", tree.Traverse())}");

        int firstKey = ReadExistingKey("Введите ключ вершины p: ", tree);
        int secondKey = ReadExistingKey("Введите ключ вершины q: ", tree);
        BstNode first = tree.Find(firstKey)!;
        BstNode second = tree.Find(secondKey)!;
        BstNode? recursiveLca = LcaFinder.FindLowestCommonAncestor(tree.Root, first, second);
        BstNode? bstLca = LcaFinder.FindLowestCommonAncestorByBstProperty(tree.Root, first, second);
        BstNode lca = recursiveLca!;

        Console.WriteLine($"Путь к p: {string.Join(" -> ", LcaFinder.PathFromRoot(first))}");
        Console.WriteLine($"Путь к q: {string.Join(" -> ", LcaFinder.PathFromRoot(second))}");
        Console.WriteLine($"LCA({firstKey}, {secondKey}) = {lca.Key}");
        Console.WriteLine($"Проверка по свойству BST: {(bstLca is null ? "не найден" : bstLca.Key.ToString())} ({(ReferenceEquals(lca, bstLca) ? "совпадает" : "расхождение")}).");
        if (ReferenceEquals(first, second))
        {
            Console.WriteLine("Вершины совпадают, поэтому LCA — сама эта вершина.");
        }
    }

    private static void PrintExponentialSeries(int[] array)
    {
        List<int> queries = new(array);
        for (int i = 0; i < SeriesMissCount; i++)
        {
            int query = i % 2 == 0
                ? Random.Shared.Next(0, array[^1] + 1)
                : Random.Shared.Next(array[^1] + 1, int.MaxValue);
            queries.Add(query);
        }

        long fibonacciTotal = 0;
        long hybridTotal = 0;
        long interpolationTotal = 0;
        long binaryTotal = 0;
        long fibonacciMin = long.MaxValue;
        long fibonacciMax = 0;
        long hybridMin = long.MaxValue;
        long hybridMax = 0;
        int fibonacciWins = 0;
        int hybridWins = 0;
        int ties = 0;
        int mismatches = 0;
        int foundCount = 0;

        foreach (int query in queries)
        {
            SearchCounter fibonacciCounter = new();
            SearchCounter hybridCounter = new();
            SearchCounter referenceCounter = new();
            int fibonacciIndex = FibonacciSearcher.Search(array, query, fibonacciCounter);
            int hybridIndex = HybridSearcher.Search(array, query, hybridCounter);
            int referenceIndex = BinarySearcher.Search(array, query, referenceCounter);

            bool fibonacciFound = fibonacciIndex >= 0 && array[fibonacciIndex] == query;
            bool hybridFound = hybridIndex >= 0 && array[hybridIndex] == query;
            bool referenceFound = referenceIndex >= 0 && array[referenceIndex] == query;
            if (fibonacciFound != referenceFound
                || hybridFound != referenceFound
                || (fibonacciIndex >= 0 && !fibonacciFound)
                || (hybridIndex >= 0 && !hybridFound)
                || (referenceIndex >= 0 && !referenceFound))
            {
                mismatches++;
            }

            if (referenceFound)
            {
                foundCount++;
            }

            fibonacciTotal += fibonacciCounter.Comparisons;
            hybridTotal += hybridCounter.Comparisons;
            interpolationTotal += hybridCounter.InterpolationComparisons;
            binaryTotal += hybridCounter.BinaryComparisons;
            fibonacciMin = Math.Min(fibonacciMin, fibonacciCounter.Comparisons);
            fibonacciMax = Math.Max(fibonacciMax, fibonacciCounter.Comparisons);
            hybridMin = Math.Min(hybridMin, hybridCounter.Comparisons);
            hybridMax = Math.Max(hybridMax, hybridCounter.Comparisons);

            if (fibonacciCounter.Comparisons < hybridCounter.Comparisons)
            {
                fibonacciWins++;
            }
            else if (hybridCounter.Comparisons < fibonacciCounter.Comparisons)
            {
                hybridWins++;
            }
            else
            {
                ties++;
            }
        }

        int queryCount = queries.Count;
        double fibonacciAverage = (double)fibonacciTotal / queryCount;
        double hybridAverage = (double)hybridTotal / queryCount;
        Console.WriteLine();
        Console.WriteLine($"Серия проверок на этом массиве ({queryCount} запросов: {array.Length} попаданий + {SeriesMissCount} случайных значений):");
        Console.WriteLine($"{"Алгоритм",-14}{"Среднее",10}{"Мин",7}{"Макс",7}{"Побед",8}");
        Console.WriteLine($"{"Фибоначчиев",-14}{fibonacciAverage,10:F2}{fibonacciMin,7}{fibonacciMax,7}{fibonacciWins,8}");
        Console.WriteLine($"{"Гибридный",-14}{hybridAverage,10:F2}{hybridMin,7}{hybridMax,7}{hybridWins,8}");
        Console.WriteLine($"Найдено запросов: {foundCount}; расхождений с эталоном: {mismatches}; ничьих: {ties}.");
        Console.WriteLine(BuildAverageVerdict(fibonacciAverage, hybridAverage));
        Console.WriteLine($"Гибрид в среднем тратит {interpolationTotal / (double)queryCount:F1} интерполяционных и {binaryTotal / (double)queryCount:F1} бинарных сравнений.");
        Console.WriteLine("На экспоненциальном массиве линейная интерполяция плохо предсказывает индекс и часто сдвигает границу лишь на несколько элементов.");
    }

    private static int[] ReadTreeSequence(string prompt)
    {
        while (true)
        {
            string input = ConsoleInput.ReadNonEmptyLine(prompt);
            string[] tokens = input.Split(new[] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            List<int> keys = new();
            HashSet<int> seen = new();
            int invalidCount = 0;
            int duplicateCount = 0;

            foreach (string token in tokens)
            {
                if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                    || value <= 0)
                {
                    invalidCount++;
                    continue;
                }

                if (!seen.Add(value))
                {
                    duplicateCount++;
                    continue;
                }

                keys.Add(value);
            }

            if (keys.Count == 0)
            {
                Console.WriteLine("Ошибка: введите хотя бы одно целое положительное число.");
                continue;
            }

            if (keys.Count > MaxTreeNodes)
            {
                Console.WriteLine($"Ошибка: допускается не более {MaxTreeNodes} чисел (сейчас {keys.Count}).");
                continue;
            }

            if (invalidCount > 0 || duplicateCount > 0)
            {
                List<string> skipped = new();
                if (invalidCount > 0)
                {
                    skipped.Add($"некорректных: {invalidCount}");
                }

                if (duplicateCount > 0)
                {
                    skipped.Add($"дубликатов: {duplicateCount}");
                }

                Console.WriteLine($"Отброшено: {string.Join(", ", skipped)}.");
            }

            return keys.ToArray();
        }
    }

    private static int ReadExistingKey(string prompt, BinarySearchTree tree)
    {
        while (true)
        {
            int key = ConsoleInput.ReadInt(prompt, 1, int.MaxValue);
            if (tree.Find(key) is not null)
            {
                return key;
            }

            Console.WriteLine("Ошибка: вершины с таким ключом нет в дереве.");
        }
    }

    private static string DescribeSearchResult(int[] array, int target, int index)
    {
        return index >= 0
            ? $"найден, индекс {index} (A[{index}] = {array[index]})"
            : $"число {target} не найдено";
    }

    private static string DescribeHybridStage(SearchCounter counter, int arrayLength, bool found)
    {
        if (counter.SwitchSize is int switchSize)
        {
            return $"переключение на бинарный при размере области {switchSize} (меньше половины от {arrayLength})";
        }

        return found
            ? "ответ найден на интерполяционном этапе"
            : "область опустела на интерполяционном этапе";
    }

    private static string BuildComparisonVerdict(long first, long second, string firstName, string secondName)
    {
        if (first < second)
        {
            return $"{firstName} сделал на {second - first} сравн. меньше.";
        }

        if (second < first)
        {
            return $"{secondName} сделал на {first - second} сравн. меньше.";
        }

        return "Оба алгоритма сделали одинаковое число сравнений.";
    }

    private static string BuildAverageVerdict(double fibonacciAverage, double hybridAverage)
    {
        if (Math.Abs(hybridAverage - fibonacciAverage) < 0.005)
        {
            return "Средние значения совпадают.";
        }

        return hybridAverage < fibonacciAverage
            ? $"В среднем гибрид быстрее на {fibonacciAverage - hybridAverage:F2} сравн."
            : $"В среднем фибоначчиев поиск быстрее на {hybridAverage - fibonacciAverage:F2} сравн.";
    }
}
