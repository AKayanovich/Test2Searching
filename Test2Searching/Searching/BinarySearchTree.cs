namespace Test2Searching.Searching;

sealed class BinarySearchTree
{
    public BinarySearchTree(IEnumerable<int> keys)
    {
        foreach (int key in keys)
        {
            Insert(key);
        }
    }

    public BstNode? Root { get; private set; }

    public int Count => SizeOf(Root);

    public int Height => HeightOf(Root);

    public bool IsAvlBalanced => CheckAvl(Root);

    // Вставка в BST: size увеличивается только у предков нового узла.
    public bool Insert(int key)
    {
        BstNode fresh = new(key);
        if (Root is null)
        {
            Root = fresh;
            return true;
        }

        BstNode current = Root;
        while (true)
        {
            if (key == current.Key)
            {
                return false;
            }

            if (key < current.Key)
            {
                if (current.Left is null)
                {
                    current.Left = fresh;
                    fresh.Parent = current;
                    break;
                }

                current = current.Left;
            }
            else
            {
                if (current.Right is null)
                {
                    current.Right = fresh;
                    fresh.Parent = current;
                    break;
                }

                current = current.Right;
            }
        }

        for (BstNode? node = fresh.Parent; node is not null; node = node.Parent)
        {
            node.Size++;
        }

        return true;
    }

    public List<int> Traverse(bool descending = false)
    {
        List<int> keys = new();
        Traverse(Root, descending, keys);
        return keys;
    }

    public BstNode? Find(int key)
    {
        BstNode? current = Root;
        while (current is not null)
        {
            if (key == current.Key)
            {
                return current;
            }

            current = key < current.Key ? current.Left : current.Right;
        }

        return null;
    }

    // k-й минимальный ключ (k — с 1): сравниваем k с размером левого поддерева.
    public BstNode? FindKthMin(int k)
    {
        if (k < 1 || k > Count)
        {
            return null;
        }

        return FindKthMin(Root, k);
    }

    // Балансировка: в поддереве размера n берём k = (n + 1) / 2 (середину),
    // поднимаем k-й минимум поворотами к корню поддерева, затем рекурсия влево и вправо.
    // Каждый выбор и каждый поворот сохраняются как отдельный ASCII-кадр.
    public List<BalanceStep> BalanceSteps()
    {
        List<BalanceStep> steps = new();
        AddStep(steps, "Исходное дерево", BalanceStepKind.Initial);
        BalanceSubtree(Root, steps);
        AddStep(steps, "Готово: дерево сбалансировано", BalanceStepKind.Done);
        return steps;
    }

    private static int SizeOf(BstNode? node)
    {
        return node?.Size ?? 0;
    }

    private static int HeightOf(BstNode? node)
    {
        return node is null ? 0 : 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));
    }

    private static bool CheckAvl(BstNode? node)
    {
        if (node is null)
        {
            return true;
        }

        return Math.Abs(HeightOf(node.Left) - HeightOf(node.Right)) <= 1
            && CheckAvl(node.Left)
            && CheckAvl(node.Right);
    }

    private static void Traverse(BstNode? node, bool descending, List<int> keys)
    {
        if (node is null)
        {
            return;
        }

        Traverse(descending ? node.Right : node.Left, descending, keys);
        keys.Add(node.Key);
        Traverse(descending ? node.Left : node.Right, descending, keys);
    }

    private static BstNode? FindKthMin(BstNode? root, int k)
    {
        BstNode? current = root;
        while (current is not null)
        {
            int leftSize = SizeOf(current.Left);
            if (k == leftSize + 1)
            {
                return current;
            }

            if (k <= leftSize)
            {
                current = current.Left;
            }
            else
            {
                k -= leftSize + 1;
                current = current.Right;
            }
        }

        return null;
    }

    private void BalanceSubtree(BstNode? subtree, List<BalanceStep> steps)
    {
        if (subtree is null || subtree.Size < 2)
        {
            return;
        }

        int size = subtree.Size;
        int k = (size + 1) / 2;
        BstNode selected = FindKthMin(subtree, k)!;
        BstNode? externalParent = subtree.Parent;
        AddStep(steps, $"Поддерево из {size} узл.: k = {k} → выбран {selected.Key}", BalanceStepKind.Select);

        while (selected.Parent != externalParent)
        {
            BstNode parent = selected.Parent!;
            bool rotateRight = ReferenceEquals(selected, parent.Left);
            string direction = rotateRight ? "вправо" : "влево";
            AddStep(
                steps,
                $"Поворот {direction} вокруг {parent.Key}: {selected.Key} поднимается",
                BalanceStepKind.Rotate);
            if (rotateRight)
            {
                RotateRight(parent);
            }
            else
            {
                RotateLeft(parent);
            }

            AddStep(
                steps,
                $"После поворота: {selected.Key} занял место {parent.Key}",
                BalanceStepKind.AfterRotation);
        }

        BalanceSubtree(selected.Left, steps);
        BalanceSubtree(selected.Right, steps);
    }

    private void AddStep(List<BalanceStep> steps, string description, BalanceStepKind kind)
    {
        steps.Add(new BalanceStep(description, TreeAsciiRenderer.Render(Root), kind));
    }

    // Поворот вправо вокруг y: левый ребёнок x становится на место y.
    private void RotateRight(BstNode y)
    {
        BstNode x = y.Left!;
        BstNode? middle = x.Right;
        BstNode? parent = y.Parent;

        x.Parent = parent;
        if (parent is null)
        {
            Root = x;
        }
        else if (ReferenceEquals(parent.Left, y))
        {
            parent.Left = x;
        }
        else
        {
            parent.Right = x;
        }

        x.Right = y;
        y.Parent = x;

        y.Left = middle;
        if (middle is not null)
        {
            middle.Parent = y;
        }

        y.Size = 1 + SizeOf(y.Left) + SizeOf(y.Right);
        x.Size = 1 + SizeOf(x.Left) + SizeOf(x.Right);
    }

    // Поворот влево вокруг x: правый ребёнок y становится на место x.
    private void RotateLeft(BstNode x)
    {
        BstNode y = x.Right!;
        BstNode? middle = y.Left;
        BstNode? parent = x.Parent;

        y.Parent = parent;
        if (parent is null)
        {
            Root = y;
        }
        else if (ReferenceEquals(parent.Left, x))
        {
            parent.Left = y;
        }
        else
        {
            parent.Right = y;
        }

        y.Left = x;
        x.Parent = y;

        x.Right = middle;
        if (middle is not null)
        {
            middle.Parent = x;
        }

        x.Size = 1 + SizeOf(x.Left) + SizeOf(x.Right);
        y.Size = 1 + SizeOf(y.Left) + SizeOf(y.Right);
    }
}
