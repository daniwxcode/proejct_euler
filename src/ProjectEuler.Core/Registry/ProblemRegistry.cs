using System.Reflection;

using ProjectEuler.Core.Abstractions;

namespace ProjectEuler.Core.Registry;

public static class ProblemRegistry
{
    private static readonly Dictionary<int, IProblem> _byId = new();
    private static bool _initialized;

    public static IReadOnlyCollection<IProblem> All => _byId.Values
        .Where(p => p != null)
        .OrderBy(p => p!.Id)
        .ToArray();

    public static void Register(IProblem p)
    {
        if (p is null) return; // ignore null registrations defensively
        _byId[p.Id] = p;
    }
    public static bool TryGet(int id, out IProblem problem) => _byId.TryGetValue(id, out problem!);

    public static void InitializeFromAssembly(Assembly asm)
    {
        if (_initialized) return;
        foreach (var t in asm.GetTypes().Where(t => typeof(IProblem).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract))
        {
            if (Activator.CreateInstance(t) is IProblem p)
                Register(p);
        }
        _initialized = true;
    }
}
