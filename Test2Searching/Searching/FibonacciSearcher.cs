namespace Test2Searching.Searching;

static class FibonacciSearcher
{
    public static int Search(int[] array, int target, SearchCounter? counter = null)
    {
        int length = array.Length;
        if (length == 0)
        {
            return -1;
        }

        // fibM — число Фибоначчи >= length; fibM2 и fibM1 — два предыдущих.
        int fibM2 = 0;
        int fibM1 = 1;
        int fibM = 1;
        while (fibM < length)
        {
            fibM2 = fibM1;
            fibM1 = fibM;
            fibM = fibM1 + fibM2;
        }

        int offset = -1;
        while (fibM > 1)
        {
            int index = Math.Min(offset + fibM2, length - 1);
            counter?.AddComparison();
            if (target == array[index])
            {
                return index;
            }

            if (target > array[index])
            {
                offset = index;
                fibM = fibM1;
                fibM1 = fibM2;
                fibM2 = fibM - fibM1;
            }
            else
            {
                fibM = fibM2;
                fibM1 = fibM1 - fibM2;
                fibM2 = fibM - fibM1;
            }
        }

        // Остаётся один непроверенный элемент справа от offset.
        if (fibM1 == 1 && offset + 1 < length)
        {
            counter?.AddComparison();
            if (target == array[offset + 1])
            {
                return offset + 1;
            }
        }

        return -1;
    }
}
