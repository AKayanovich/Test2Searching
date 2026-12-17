namespace Test2Searching.Searching;

enum BalanceStepKind
{
    Initial,
    Select,
    Rotate,
    AfterRotation,
    Done
}

sealed record BalanceStep(string Description, string Tree, BalanceStepKind Kind);
