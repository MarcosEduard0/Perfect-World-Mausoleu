namespace PW.Mausoleu;

public static class PuzzleBoard
{
    // Disposicao confirmada pelo usuario no Circulo das Nove Estrelas.
    public static IReadOnlyList<string> Names { get; } = Array.AsReadOnly(new[]
    {
        "Xun", "Li", "Kun",
        "Zhen", "Zhong", "Dui",
        "Gen", "Kan", "Qian"
    });

    public static IReadOnlyList<string> Positions { get; } = Array.AsReadOnly(new[]
    {
        "superior esquerda", "superior centro", "superior direita",
        "meio esquerda", "centro", "meio direita",
        "inferior esquerda", "inferior centro", "inferior direita"
    });
}
