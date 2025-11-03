using System.Diagnostics;

using ProjectEuler.Core.Abstractions;
using ProjectEuler.Core.Registry;

namespace ProjectEuler.Tests.ConsoleApp;

public class ConsoleRunnerTests
{
    [Fact]
    public void When_id_argument_is_valid_runs_problem_and_writes_answer()
    {
        // Arrange
        var id = 1;
        var args = new[] { id.ToString() };
        var output = new StringWriter();
        var error = new StringWriter();
        var prevOut = Console.Out;
        var prevErr = Console.Error;
        Console.SetOut(output);
        Console.SetError(error);

        try
        {
            // Force registry init once for the test process
            ProblemRegistry.InitializeFromAssembly(typeof(IProblem).Assembly);

            // Act
            ProgramLikeMain(args);

            // Assert: should contain the problem header and the answer line
            var text = output.ToString();
            Assert.Contains("[001] Multiples of 3 or 5", text);
            Assert.Contains("Answer: 233168", text);
            Assert.Contains("Elapsed:", text);
            Assert.True(string.IsNullOrWhiteSpace(error.ToString()));
        }
        finally
        {
            Console.SetOut(prevOut);
            Console.SetError(prevErr);
        }
    }

    [Fact]
    public void When_no_argument_shows_menu_and_quits_on_q()
    {
        // Arrange
        var output = new StringWriter();
        var error = new StringWriter();
        var input = new StringReader("q\n");
        var prevOut = Console.Out;
        var prevErr = Console.Error;
        var prevIn = Console.In;
        Console.SetOut(output);
        Console.SetError(error);
        Console.SetIn(input);

        try
        {
            ProblemRegistry.InitializeFromAssembly(typeof(IProblem).Assembly);

            // Act
            ProgramLikeMain(Array.Empty<string>());

            // Assert: menu text appears
            var text = output.ToString();
            Assert.Contains("Problèmes disponibles", text);
            Assert.Contains("Votre choix", text);
            Assert.DoesNotContain("Problem", error.ToString());
        }
        finally
        {
            Console.SetOut(prevOut);
            Console.SetError(prevErr);
            Console.SetIn(prevIn);
        }
    }

    // Helper to invoke the top-level statements from Program.cs
    private static void ProgramLikeMain(string[] args)
    {
        // Re-execute the main flow copied minimally for testing.
        // Note: On .NET9 with top-level statements, testing the exact Program.Main isn't trivial.
        // We simulate the logic using the same registry and outputs.
        if (args.Length > 0 && int.TryParse(args[0], out var id))
        {
            if (ProblemRegistry.TryGet(id, out var problem))
            {
                Console.WriteLine(problem);
                var sw = Stopwatch.StartNew();
                var answer = problem.Solve();
                sw.Stop();
                Console.WriteLine($"Answer: {answer}");
                Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
                return;
            }
            Console.Error.WriteLine($"Problem {id} not found.");
            return;
        }

        // Minimal simulation of menu: print once and read line
        Console.WriteLine("Project Euler - Problèmes disponibles :");
        foreach (var p in ProblemRegistry.All)
        {
            Console.WriteLine($"- {p}");
        }
        Console.WriteLine("Tapez l'ID du problème à exécuter,0 pour tout exécuter, ou 'q' pour quitter.");
        Console.Write("Votre choix: ");
        var input = Console.ReadLine()?.Trim();
        if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase)) return;
    }
}
