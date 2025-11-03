namespace ProjectEuler.Core.Abstractions;

public interface IProblem
{
 int Id { get; }
 string Title { get; }
 string Solve();
 string ToString();
}
