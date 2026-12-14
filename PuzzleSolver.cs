using System.Numerics;
namespace PW.Mausoleu;
public static class PuzzleSolver
{
 public const int All = 511;
 public static readonly int[] Masks = Enumerable.Range(0,9).Select(i => Enumerable.Range(0,9).Where(j => Math.Abs(i/3-j/3)+Math.Abs(i%3-j%3)<=1).Aggregate(0,(m,j)=>m|(1<<j))).ToArray();
 public static int Apply(int state,int move)=>state^Masks[move];
 public static (int[] Moves,int Target)? Solve(int state,int goal=0)
 {
  int best=10; (int[],int)? result=null;
  for(int p=0;p<=All;p++) { int count=BitOperations.PopCount((uint)p); if(count>=best)continue; int s=state; for(int i=0;i<9;i++) if((p&(1<<i))!=0)s=Apply(s,i);
   if((goal==0&&(s==0||s==All))||(goal==1&&s==All)||(goal==2&&s==0)){best=count;result=(Enumerable.Range(0,9).Where(i=>(p&(1<<i))!=0).ToArray(),s);}
  } return result;
 }
}
