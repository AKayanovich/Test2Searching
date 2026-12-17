namespace Test2Searching.Searching;

static class LcaFinder
{
    // Общий рекурсивный алгоритм: если p и q нашлись в разных поддеревьях, текущий узел — LCA.
    public static BstNode? FindLowestCommonAncestor(BstNode? root, BstNode p, BstNode q)
    {
        if (root is null || ReferenceEquals(root, p) || ReferenceEquals(root, q))
        {
            return root;
        }

        BstNode? left = FindLowestCommonAncestor(root.Left, p, q);
        BstNode? right = FindLowestCommonAncestor(root.Right, p, q);
        if (left is not null && right is not null)
        {
            return root;
        }

        return left ?? right;
    }

    // Проверка по свойству BST: спускаемся, пока p и q лежат по одну сторону.
    public static BstNode? FindLowestCommonAncestorByBstProperty(BstNode? root, BstNode p, BstNode q)
    {
        BstNode? current = root;
        while (current is not null)
        {
            if (p.Key < current.Key && q.Key < current.Key)
            {
                current = current.Left;
            }
            else if (p.Key > current.Key && q.Key > current.Key)
            {
                current = current.Right;
            }
            else
            {
                return current;
            }
        }

        return null;
    }

    public static List<int> PathFromRoot(BstNode node)
    {
        List<int> path = new();
        for (BstNode? current = node; current is not null; current = current.Parent)
        {
            path.Add(current.Key);
        }

        path.Reverse();
        return path;
    }
}
