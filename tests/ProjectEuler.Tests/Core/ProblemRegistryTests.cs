using ProjectEuler.Core.Abstractions;
using ProjectEuler.Core.Registry;
using ProjectEuler.Core.Problems;

namespace ProjectEuler.Tests.Core;

public class ProblemRegistryTests
{
    [Fact]
    public void InitializeFromAssembly_registers_problems_and_can_retrieve_by_id()
    {
        // Act
        ProblemRegistry.InitializeFromAssembly(typeof(IProblem).Assembly);

        // Assert
        Assert.NotEmpty(ProblemRegistry.All);
        var ok = ProblemRegistry.TryGet(1, out var p1);
        Assert.True(ok);
        Assert.NotNull(p1);
        Assert.Equal(1, p1!.Id);
    }

    [Fact]
    public void Problem001_metadata_and_formatting_are_correct()
    {
        // Arrange
        var p = new Problem001();

        // Assert
        Assert.Equal(1, p.Id);
        Assert.Equal("Multiples of 3 or 5", p.Title);
        Assert.Equal("[001] Multiples of 3 or 5", p.ToString());
    }

    [Fact]
    public void Problem001_solve_returns_expected_answer()
    {
        // Arrange
        var p = new Problem001();

        // Act
        var answer = p.Solve();

        // Assert
        Assert.Equal("233168", answer);
    }
}
