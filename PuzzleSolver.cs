using System.Numerics;

namespace PW.Mausoleu;

public enum PuzzleGoal
{
    AllWhite,
    AllBlack
}

public static class PuzzleSolver
{
    // Um bit ligado representa uma esfera branca, em ordem de leitura da grade.
    public const int All = (1 << 9) - 1;

    // Propria esfera e vizinhas ortogonais; nao inclui diagonais.
    private static readonly int[] MoveMasks = Enumerable.Range(0, 9)
        .Select(i => Enumerable.Range(0, 9)
            .Where(j => Math.Abs(i / 3 - j / 3) + Math.Abs(i % 3 - j % 3) <= 1)
            .Aggregate(0, (mask, j) => mask | (1 << j)))
        .ToArray();

    public static IReadOnlyList<int> Masks { get; } = Array.AsReadOnly(MoveMasks);

    public static int Apply(int state, int move)
    {
        ValidateState(state);
        if (move < 0 || move >= 9)
            throw new ArgumentOutOfRangeException(nameof(move));
        return state ^ MoveMasks[move];
    }

    public static (int[] Moves, int Target)? Solve(int state, PuzzleGoal goal)
    {
        ValidateState(state);
        int target = goal switch
        {
            PuzzleGoal.AllWhite => All,
            PuzzleGoal.AllBlack => 0,
            _ => throw new ArgumentOutOfRangeException(nameof(goal))
        };

        int bestCount = 10;
        (int[] Moves, int Target)? result = null;
        for (int combination = 0; combination <= All; combination++)
        {
            int count = BitOperations.PopCount((uint)combination);
            if (count >= bestCount) continue;

            int finalState = state;
            for (int move = 0; move < 9; move++)
                if ((combination & (1 << move)) != 0)
                    finalState ^= MoveMasks[move];

            if (finalState != target) continue;
            bestCount = count;
            result = (Enumerable.Range(0, 9)
                .Where(move => (combination & (1 << move)) != 0).ToArray(), target);
        }
        return result;
    }

    private static void ValidateState(int state)
    {
        if (state < 0 || state > All)
            throw new ArgumentOutOfRangeException(nameof(state));
    }
}
