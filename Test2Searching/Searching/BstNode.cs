namespace Test2Searching.Searching;

sealed class BstNode
{
    public BstNode(int key)
    {
        Key = key;
    }

    public int Key { get; }

    public BstNode? Left { get; set; }

    public BstNode? Right { get; set; }

    public BstNode? Parent { get; set; }

    public int Size { get; set; } = 1;
}
