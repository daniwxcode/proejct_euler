namespace ProjectEuler.Core.Problems;

public sealed class Problem001 : Abstractions.IProblem
{
    public int Id => 1;
    public string Title => "Multiples of 3 or 5";
    public override string ToString() => $"[{Id:000}] {Title}";
    public string Solve()
    {
        long sum = 0;
        for (int i = 1; i < 1000; i++)
        {
            if (i % 3 == 0 || i % 5 == 0) sum += i;
        }
        return sum.ToString(); // expected233168
    }
}
