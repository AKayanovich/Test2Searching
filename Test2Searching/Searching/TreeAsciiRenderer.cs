namespace Test2Searching.Searching;

static class TreeAsciiRenderer
{
    // ASCII-дерево: узлы раскладываются по in-order позициям, уровни — по две строки.
    public static string Render(BstNode? root)
    {
        if (root is null)
        {
            return "Дерево пустое";
        }

        List<(BstNode Node, int Depth)> nodes = new();
        CollectInOrder(root, 0, nodes);

        int maxKeyLength = 0;
        int maxDepth = 0;
        foreach (var (node, depth) in nodes)
        {
            maxKeyLength = Math.Max(maxKeyLength, node.Key.ToString().Length);
            maxDepth = Math.Max(maxDepth, depth);
        }

        int width = Math.Max(4, maxKeyLength + 2);
        int rows = (2 * maxDepth) + 1;
        int columns = nodes.Count * width;
        char[][] grid = new char[rows][];
        for (int row = 0; row < rows; row++)
        {
            grid[row] = new char[columns];
            Array.Fill(grid[row], ' ');
        }

        Dictionary<BstNode, (int X, int Depth)> positions = new();
        for (int i = 0; i < nodes.Count; i++)
        {
            BstNode node = nodes[i].Node;
            int depth = nodes[i].Depth;
            int x = (i * width) + (width / 2);
            positions.Add(node, (x, depth));

            string text = node.Key.ToString();
            int start = x - (text.Length / 2);
            for (int j = 0; j < text.Length; j++)
            {
                grid[2 * depth][start + j] = text[j];
            }
        }

        // Соединители: /----+----\ на строке между уровнями.
        foreach (var (node, _) in nodes)
        {
            (int x, int depth) = positions[node];
            int connectorRow = (2 * depth) + 1;
            if (connectorRow >= rows)
            {
                continue;
            }

            int? leftX = node.Left is null ? null : positions[node.Left].X;
            int? rightX = node.Right is null ? null : positions[node.Right].X;
            if (leftX is null && rightX is null)
            {
                continue;
            }

            if (leftX is int lx)
            {
                grid[connectorRow][lx] = '/';
                for (int column = lx + 1; column < x; column++)
                {
                    grid[connectorRow][column] = '-';
                }
            }

            if (rightX is int rx)
            {
                grid[connectorRow][rx] = '\\';
                for (int column = x + 1; column < rx; column++)
                {
                    grid[connectorRow][column] = '-';
                }
            }

            grid[connectorRow][x] = '+';
        }

        List<string> lines = new();
        foreach (char[] row in grid)
        {
            string line = new string(row).TrimEnd();
            if (line.Length > 0)
            {
                lines.Add(line);
            }
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static void CollectInOrder(BstNode? node, int depth, List<(BstNode Node, int Depth)> nodes)
    {
        if (node is null)
        {
            return;
        }

        CollectInOrder(node.Left, depth + 1, nodes);
        nodes.Add((node, depth));
        CollectInOrder(node.Right, depth + 1, nodes);
    }
}
