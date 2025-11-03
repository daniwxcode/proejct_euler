# Project Euler en .NET9 – une base simple pour bien commencer

Un projet prêt à l’emploi pour t’aider à te lancer dans Project Euler en C#. C’est le genre de point de départ que j’aurais voulu avoir quand j’ai commencé : simple, lisible, et qui te laisse te concentrer sur la résolution des problèmes.

## Ce que tu y trouveras
- Découverte automatique des problèmes (`IProblem`) via réflexion
- Menu interactif en console:
 - Liste des problèmes disponibles
 - Saisie d’un ID pour exécuter un problème
 - `0` pour tout exécuter
 - `q` pour quitter
 - Retour au menu après chaque exécution
- Chronométrage des exécutions (ms)
- Structure claire pour ajouter de nouveaux problèmes

## Prérequis
- SDK .NET9 installé

## Utilisation
- Lancer le mode interactif:
 - `dotnet run --project src/ProjectEuler.Console`
- Exécuter directement un problème (ex:1):
 - `dotnet run --project src/ProjectEuler.Console --1`
 - Note: `--` sépare les arguments de `dotnet` de ceux de l’application.

Dans le menu interactif, suis les instructions:
- « Tapez l'ID du problème à exécuter,0 pour tout exécuter, ou 'q' pour quitter. »

## Ajouter un nouvel exercice
1) Crée un fichier dans `src/ProjectEuler.Core/Problems`, par ex. `Problem002.cs`
2) Implémente l’interface `IProblem`:

```csharp
using ProjectEuler.Core.Abstractions;

namespace ProjectEuler.Core.Problems;

public sealed class Problem002 : IProblem
{
 public int Id =>2;
 public string Title => "Even Fibonacci numbers";
 public override string ToString() => $"[{Id:000}] {Title}";
 public string Solve()
 {
 // ta solution ici
 return "answer";
 }
}
```

3) Aucun enregistrement manuel n’est nécessaire: le runner découvre automatiquement toutes les classes `IProblem` via réflexion.

## Structure
- `src/ProjectEuler.Core`
 - `Abstractions/IProblem.cs`
 - `Registry/ProblemRegistry.cs`
 - `Problems/Problem001.cs`
- `src/ProjectEuler.Console`
 - `Program.cs`
- `ProjectEuler.sln`

## Conseils pour progresser
- Commence par une solution correcte puis optimise si besoin
- Observe les temps d’exécution avant/après refactoring
- Note tes idées et hypothèses dans le code
- Garde les solutions simples et itère

## Contribuer
- PR bienvenues: nouveaux problèmes, améliorations, refactorings
- Vise la clarté et l’accessibilité pour les débutants

Bonne aventure sur Project Euler et amuse-toi en C# ! 🚀
