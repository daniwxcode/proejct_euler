using ProjectEuler.Core.Registry;
using ProjectEuler.Core.Abstractions;

// discover and register problems from Core assembly
ProblemRegistry.InitializeFromAssembly(typeof(IProblem).Assembly);

if (args.Length > 0 && int.TryParse(args[0], out var id))
{
    if (ProblemRegistry.TryGet(id, out var problem))
    {
        Console.WriteLine(problem);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var answer = problem.Solve();
        sw.Stop();
        Console.WriteLine($"Answer: {answer}");
        Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
        return; // success
    }

    Console.Error.WriteLine($"Problem {id} not found.");
    return; // not found
}

// Interactive menu when no id argument is provided
MenuLoop();

void MenuLoop()
{
    while (true)
    {
        Console.WriteLine("Project Euler - Problèmes disponibles :");
        foreach (var p in ProblemRegistry.All)
        {
            Console.WriteLine($"- {p}");
        }
        Console.WriteLine("Tapez l'ID du problème à exécuter,0 pour tout exécuter, ou 'q' pour quitter.");
        Console.Write("Votre choix: ");
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Entrée vide. Veuillez saisir un ID valide,0, ou 'q'.\n");
            continue;
        }

        if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Au revoir.");
            return;
        }

        if (!int.TryParse(input, out var choice) || choice < 0)
        {
            Console.WriteLine("Entrée invalide. Veuillez saisir un ID numérique valide,0, ou 'q'.\n");
            continue;
        }

        if (choice == 0)
        {
            RunAllProblems();
            Console.WriteLine();
            continue; // back to menu
        }

        if (!ProblemRegistry.TryGet(choice, out var problem))
        {
            Console.WriteLine($"Le problème {choice} n'existe pas. Veuillez réessayer.\n");
            continue;
        }

        RunProblem(problem);
        Console.WriteLine();
        // loop back to menu
    }
}

void RunAllProblems()
{
    Console.WriteLine("Exécution de tous les problèmes...");
    foreach (var p in ProblemRegistry.All)
    {
        RunProblem(p);
    }
}

void RunProblem(IProblem problem)
{
    Console.WriteLine(problem);
    var sw = System.Diagnostics.Stopwatch.StartNew();
    var answer = problem.Solve();
    sw.Stop();
    Console.WriteLine($"Answer: {answer}");
    Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
}
