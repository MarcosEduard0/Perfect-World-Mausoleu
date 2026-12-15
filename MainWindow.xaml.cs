using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
namespace PW.Mausoleu;

public partial class MainWindow : Window
{
    readonly string[] names = PuzzleBoard.Names.ToArray();
    readonly string[] stars = { "32,29 30,51 67,62 44,75", "29,30 66,55 35,67 28,45", "30,38 63,24 41,55 70,67", "30,64 65,44 62,27 40,55", "27,62 65,27 40,48 68,68", "30,40 66,27 43,52 69,69", "30,55 67,34 47,22 63,68", "30,68 44,45 67,34 28,27", "33,27 29,47 70,55 45,70" };
    int state = 511; int? target; int[] moves = Array.Empty<int>(); int completed; bool ready;
    public MainWindow() { InitializeComponent(); ready = true; Render(); }
    static Color C(string s) => (Color)ColorConverter.ConvertFromString(s);
    static SolidColorBrush B(string s) => new(C(s));
    void Render()
    {
        Board.Children.Clear(); for (int i = 0; i < 9; i++)
        {
            int index = i; bool white = (state & (1 << i)) != 0; int rank = Array.IndexOf(moves, i); bool pending = rank >= completed && rank >= 0;
            var panel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center }; var canvas = new Canvas { Width = 96, Height = 96 };
            var orb = new Ellipse { Width = 82, Height = 82, Stroke = B(pending ? "#55DC9A" : white ? "#DCE7FA" : "#344155"), StrokeThickness = pending ? 3 : 1.5, Fill = new RadialGradientBrush(new GradientStopCollection { new(C(white ? "#FFFFFF" : "#25252E"), 0), new(C(white ? "#939FB9" : "#111723"), .40), new(C(white ? "#39465D" : "#0B1019"), .78), new(C(white ? "#DCE7FA" : "#283142"), 1) }) };
            if (pending || white) orb.Effect = new DropShadowEffect { Color = C(pending ? "#42D58C" : "#ABBFE2"), BlurRadius = pending ? 15 : 9, ShadowDepth = 0, Opacity = .65 }; Canvas.SetLeft(orb, 7); Canvas.SetTop(orb, 7); canvas.Children.Add(orb);
            var points = PointCollection.Parse(stars[i]); canvas.Children.Add(new Polyline { Points = points, Stroke = B("#E4AE71"), StrokeThickness = 1.5 }); foreach (var p in points) { var star = new Ellipse { Width = 5, Height = 5, Fill = B("#FFF0CB"), Effect = new DropShadowEffect { Color = C("#FFD18B"), BlurRadius = 7, ShadowDepth = 0, Opacity = 1 } }; Canvas.SetLeft(star, p.X - 2.5); Canvas.SetTop(star, p.Y - 2.5); canvas.Children.Add(star); }
            if (pending) { var badge = new Border { Width = 25, Height = 25, CornerRadius = new CornerRadius(13), Background = B("#19834F"), BorderBrush = B("#8AEFB9"), BorderThickness = new Thickness(1), Child = new TextBlock { Text = (rank + 1).ToString(), Foreground = Brushes.White, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } }; Canvas.SetLeft(badge, 67); Canvas.SetTop(badge, 1); canvas.Children.Add(badge); }
            panel.Children.Add(new Viewbox { MaxWidth = 96, Child = canvas }); panel.Children.Add(new TextBlock { Text = names[i], Foreground = B("#D5DEEB"), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 5) }); var button = new Button { Content = panel, Background = Brushes.Transparent, Padding = new Thickness(0), Margin = new Thickness(1), ToolTip = $"{names[i]} ({PuzzleBoard.Positions[i]})\nClique para informar a cor.\nNa simulação, bater aqui inverte: " + string.Join(", ", Enumerable.Range(0, 9).Where(j => (PuzzleSolver.Masks[i] & (1 << j)) != 0).Select(j => names[j])) }; button.Click += (_, _) => { state ^= 1 << index; Clear(); Render(); }; Board.Children.Add(button);
        }
        int whites = BitOperations.PopCount((uint)state); Counts.Text = $"Brancas: {whites}    •    Pretas: {9 - whites}"; Next.IsEnabled = Simulate.IsEnabled = target.HasValue && completed < moves.Length;
        if (target.HasValue) { Status.Text = state == target.Value ? (moves.Length == 0 ? "O tabuleiro informado já está resolvido" : "Objetivo atingido na simulação") : $"Solução: {moves.Length - completed} golpe(s) restante(s)"; Sequence.Text = $"Todas {(target == PuzzleSolver.All ? "brancas" : "pretas")}\n" + (state == target.Value ? "Nenhum golpe restante." : string.Join("\n", moves.Select((j, rank) => (j, rank)).Skip(completed).Select(item => $"{item.rank + 1}. {names[item.j]} ({PuzzleBoard.Positions[item.j]})"))); } else { Status.Text = "Pronto para resolver"; Sequence.Text = "Informe as cores acima."; }
    }
    void Clear() { target = null; moves = Array.Empty<int>(); completed = 0; }
    void Solve(object s, RoutedEventArgs e) { if (Goal.SelectedItem is not ComboBoxItem { Tag: PuzzleGoal goal }) return; var r = PuzzleSolver.Solve(state, goal); Clear(); if (r.HasValue) { moves = r.Value.Moves; target = r.Value.Target; } Render(); if (!r.HasValue) { Status.Text = "Nenhuma solução encontrada"; Sequence.Text = "Verifique as regras e o estado."; } }
    void Step(object s, RoutedEventArgs e) { if (completed < moves.Length) { state = PuzzleSolver.Apply(state, moves[completed++]); Render(); } }
    void Finish(object s, RoutedEventArgs e) { while (completed < moves.Length) state = PuzzleSolver.Apply(state, moves[completed++]); Render(); }
    void Reset(object s, RoutedEventArgs e) { state = 511; Clear(); Render(); }
    void GoalChanged(object s, SelectionChangedEventArgs e) { if (ready) { Clear(); Render(); } }
    void Pin(object s, RoutedEventArgs e) { Topmost = ((CheckBox)s).IsChecked == true; }
}
