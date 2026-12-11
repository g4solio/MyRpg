# Getting started

This page gets the engine running on your machine, and works out a first sheet from the D&D rules of the repository.
You need git and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

## Get the code and run the tests

```
git clone https://github.com/g4solio/MyRpg.git
cd MyRpg
dotnet test
```

Every test passes. They work out sheets from made-up rules and from the D&D rules as they ship.
The [README](https://github.com/g4solio/MyRpg#what-is-here) says what each folder holds.

## Make a program that uses the engine

There is no package to install yet: a program references the project of the engine.
Next to the `MyRpg` folder, make a console program and point it at `MyRpg.Rules`, which brings the engine with it:

```
cd ..
dotnet new console -o MySheet
cd MySheet
dotnet add reference ../MyRpg/src/MyRpg.Rules/MyRpg.Rules.csproj
```

Replace the content of `Program.cs` with:

```csharp
using MyRpg.Core;
using MyRpg.Rules;

var rules = Rulebook.Load("../MyRpg/rules/dnd5e");

var monk = new Character(rules.Layer("Base"));
monk.Set("Strength", 10);
monk.Set("Dexterity", 16);
monk.Set("Constitution", 14);
monk.Set("Intelligence", 10);
monk.Set("Wisdom", 14);
monk.Set("Charisma", 8);

monk.Choose(monk.OpenChoices.Single(), rules.Layer("Monk as first class"));
monk.Add(rules.Layer("Monk 1"));

Console.WriteLine($"AC {monk.Sheet["AC"]}, HP {monk.Sheet["HP"]}");

foreach (var step in monk.Sheet.Explain("ArmorBase"))
    Console.WriteLine($"  {step.Source}: {step.Operation} {step.Amount}");

foreach (var choice in monk.OpenChoices)
    Console.WriteLine($"Still to choose: {choice.Name}, for {choice.Source}");
```

Run it from the `MySheet` folder, so that the path to the rules is right:

```
dotnet run
```

```
AC 15, HP 10
  Base: AtLeast 13
  Monk 1: AtLeast 15
Still to choose: Skills, for Monk as first class
```

## What happened

- `Rulebook.Load` read every rule file of `rules/dnd5e`. A mistake in a file would stop it here, with the file and the line.
- The character starts from the layer `Base`, which says where every value starts. The six numbers are the ones the player typed in.
- The base layer asks for the class the character starts with. `OpenChoices` holds that question, and `Choose` answers it.
- `Monk 1`, the first level of the Monk, is a layer like any other.
- The sheet is worked out from all of that. The armor class is 15: the Monk's 10 + 3 for Dexterity + 2 for Wisdom
  beats the 10 + 3 of the base rules. `Explain` shows both steps. The hit points are the 8 of a first-level Monk, + 2 for Constitution.
- The Monk as first class asks for two skills, so a choice is still open. The sheet is worked out anyway.

## Next

- Write the rules of your own game: [[Your first rule file|Your-first-rule-file]]. It reuses this program.
- See the rest of what a program can do: [[Using the engine from code|Using-the-engine-from-code]].
