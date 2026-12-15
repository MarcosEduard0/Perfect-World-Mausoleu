using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using PW.Mausoleu;

// Oraculo independente: listas explicitas de vizinhos e busca em largura.
// Os testes matematicos nao substituem a validacao dos nove golpes no jogo.
int[][] affected =
[
    [0, 1, 3], [0, 1, 2, 4], [1, 2, 5],
    [0, 3, 4, 6], [1, 3, 4, 5, 7], [2, 4, 5, 8],
    [3, 6, 7], [4, 6, 7, 8], [5, 7, 8]
];
string[] expectedNames = ["Xun", "Li", "Kun", "Zhen", "Zhong", "Dui", "Gen", "Kan", "Qian"];

int IndependentMove(int state, int move)
{
    foreach (int cell in affected[move]) state ^= 1 << cell;
    return state;
}

void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

void Reject(Action action, string message)
{
    try { action(); }
    catch (ArgumentOutOfRangeException) { return; }
    throw new Exception(message);
}

Check(PuzzleBoard.Names.SequenceEqual(expectedNames), "Disposicao diferente da confirmada no jogo");
// Relato do usuario: GEN preta acende, ZHEN branca apaga, KAN preta acende.
Check(PuzzleSolver.Apply(1 << 3, 6) == ((1 << 6) | (1 << 7)), "Regressao do golpe em GEN");
Check(PuzzleSolver.Masks[6] == ((1 << 3) | (1 << 6) | (1 << 7)), "GEN deve afetar somente GEN, ZHEN e KAN");

int checkedSolutions = 0;
foreach (PuzzleGoal goal in Enum.GetValues<PuzzleGoal>())
{
    int target = goal == PuzzleGoal.AllWhite ? 511 : 0;
    int[] distances = Enumerable.Repeat(-1, 512).ToArray();
    Queue<int> queue = new();
    distances[target] = 0;
    queue.Enqueue(target);
    while (queue.TryDequeue(out int current))
        for (int move = 0; move < 9; move++)
        {
            int next = IndependentMove(current, move);
            if (distances[next] != -1) continue;
            distances[next] = distances[current] + 1;
            queue.Enqueue(next);
        }

    for (int state = 0; state < 512; state++)
    {
        var result = PuzzleSolver.Solve(state, goal);
        Check(result.HasValue == (distances[state] >= 0), $"Alcancabilidade: {state}/{goal}");
        if (!result.HasValue) continue;
        var solution = result.Value;
        Check(solution.Target == target, $"Objetivo incorreto: {state}/{goal}");
        Check(solution.Moves.Length == distances[state], $"Solucao nao minima: {state}/{goal}");
        Check(solution.Moves.Distinct().Count() == solution.Moves.Length, "Golpe repetido");
        int simulated = state;
        foreach (int move in solution.Moves) simulated = IndependentMove(simulated, move);
        Check(simulated == target, $"Resultado incorreto: {state}/{goal}");
        checkedSolutions++;

        for (int move = 0; move < 9; move++)
        {
            Check(PuzzleSolver.Apply(state, move) == IndependentMove(state, move), "Vizinhanca incorreta");
            Check(PuzzleSolver.Apply(PuzzleSolver.Apply(state, move), move) == state, "Golpe nao reversivel");
        }
    }

    Check(PuzzleSolver.Solve(target, goal)!.Value.Moves.Length == 0, "Estado ja resolvido");
    var genSolution = PuzzleSolver.Solve(IndependentMove(target, 6), goal)!.Value;
    Check(genSolution.Moves.SequenceEqual(new[] { 6 }), "Estado a um golpe de GEN deve indicar GEN");
    int inverted = target;
    foreach (int move in new[] { 0, 2, 4, 6, 8 }) inverted = IndependentMove(inverted, move);
    Check(inverted == (target ^ 511), "Cantos e centro devem inverter o tabuleiro inteiro");
}

Reject(() => PuzzleSolver.Solve(-1, PuzzleGoal.AllWhite), "Estado negativo aceito");
Reject(() => PuzzleSolver.Solve(512, PuzzleGoal.AllBlack), "Estado fora do tabuleiro aceito");
Reject(() => PuzzleSolver.Solve(0, (PuzzleGoal)2), "Terceiro objetivo aceito");
Reject(() => PuzzleSolver.Apply(0, -1), "Golpe negativo aceito");
Reject(() => PuzzleSolver.Apply(0, 9), "Golpe fora do tabuleiro aceito");
Console.WriteLine($"OK: {checkedSolutions} solucoes (512 estados x 2 objetivos), resultado e minimalidade por BFS independente; regressao GEN, vizinhanca, reversibilidade e limites.");

Exception? uiFailure = null;
Thread uiThread = new(() =>
{
    MainWindow? window = null;
    try
    {
        window = new MainWindow();
        T Find<T>(string name) where T : FrameworkElement => (T)window.FindName(name);
        void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var goal = Find<ComboBox>("Goal");
        var board = Find<UniformGrid>("Board");
        var sequence = Find<TextBlock>("Sequence");
        var status = Find<TextBlock>("Status");
        var counts = Find<TextBlock>("Counts");
        var next = Find<Button>("Next");
        var finish = Find<Button>("Simulate");
        var solve = Find<Button>("SolveButton");
        var reset = Find<Button>("ResetButton");
        Check(goal.Items.Count == 2, "A interface deve oferecer somente dois objetivos");
        Check(((ComboBoxItem)goal.Items[0]).Tag is PuzzleGoal.AllWhite, "Opcao branca incorreta");
        Check(((ComboBoxItem)goal.Items[1]).Tag is PuzzleGoal.AllBlack, "Opcao preta incorreta");
        for (int i = 0; i < 9; i++)
        {
            var label = (TextBlock)((StackPanel)((Button)board.Children[i]).Content).Children[1];
            Check(label.Text == expectedNames[i], $"Nome na posicao {i} incorreto");
        }

        // Informar um estado que fica todo branco com um unico golpe em GEN.
        foreach (int i in new[] { 3, 6, 7 }) Click((Button)board.Children[i]);
        Click(solve);
        Check(sequence.Text.Contains("1. Gen (inferior esquerda)"), "Sequencia branca deve apontar GEN");
        Check(next.IsEnabled && finish.IsEnabled, "Simulacao deve estar habilitada");
        Click(next);
        Check(counts.Text.Contains("Brancas: 9") && !next.IsEnabled, "Golpe em GEN deve completar brancas");
        Check(status.Text == "Objetivo atingido na simulação", "Conclusao deve indicar simulacao");

        goal.SelectedIndex = 1;
        Check(!next.IsEnabled && sequence.Text == "Informe as cores acima.", "Troca de objetivo deve limpar solucao");
        Click(solve);
        Check(sequence.Text.StartsWith("Todas pretas"), "Segundo objetivo deve ser preto");
        Click(finish);
        Check(counts.Text.Contains("Pretas: 9") && !finish.IsEnabled, "Simulacao deve completar pretas");
        Click(solve);
        Check(status.Text.Contains("já está resolvido"), "Estado resolvido nao deve exigir golpes");

        goal.SelectedIndex = 0;
        Click(solve);
        Click((Button)board.Children[0]);
        Check(!next.IsEnabled && sequence.Text == "Informe as cores acima.", "Edicao manual deve invalidar solucao");
        Click(reset);
        Check(counts.Text.Contains("Brancas: 9"), "Reiniciar deve restaurar brancas");
        Click(solve);
        Check(status.Text.Contains("já está resolvido"), "Brancas resolvidas nao devem exigir golpes");
        Console.WriteLine("OK: interface WPF carregada sem exibir janela; dois objetivos, nomes/posicoes, sequencia GEN, simulacoes, troca de objetivo, edicao manual e reinicio.");
    }
    catch (Exception ex) { uiFailure = ex; }
    finally { window?.Close(); }
});
uiThread.SetApartmentState(ApartmentState.STA);
uiThread.Start();
uiThread.Join();
if (uiFailure != null) throw new Exception("Falha no teste WPF", uiFailure);
