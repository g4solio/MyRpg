# MyRpg

A fork of [MyDnD](https://github.com/enrico9034/MyDnD) that is no longer tied to one game.

## Did you ever think "that's so much time wasted arranging my character sheet"?
Whether it is DnD or another RP game, that shouldn't be the case.
We think that you should spend time on things that matter, and not on checking that every rule, even the most obscure, is followed.

## The Goal
That's why we are developing MyRpg: this tool does all the heavy lifting during the creation and update of your character sheet.
Once all the rules of your preferred RPG are loaded into the system (it will be very easy: they are plain YAML files),
they will be respected and activated only when necessary.

## How rules look
A character is a stack of layers: a race, a class level, a feat, an item.
Each layer says what it adds to the sheet:

```yaml
name: Dwarf
sheet:
  Constitution: { add: 2 }
```

The base layer says where every value starts:

```yaml
name: Base
sheet:
  Constitution: 0
  ConstitutionMod: floor((Constitution - 10) / 2)
  HP: 10 + ConstitutionMod
```

Besides `add` there are `at_least` and `at_most`, for a value that is never lower or never higher than something,
and any line can have an `if`:

```yaml
name: Belt of Giant Strength
sheet:
  Strength: { at_least: 21 }
---
name: Chain Mail
sheet:
  Speed: { add: -10, if: Strength < 13 }
```

The sheet is worked out again from the layers every time something changes,
and every number can tell where it comes from.
A layer can also list features in words, ask the player to pick other layers,
and say with checks what the rules ask of the character. A class is written level by level.

[Rule files](docs/rule-files.md) describes the idea and everything a rule file can say.

## What is here

| Folder | What it holds |
|---|---|
| [src/MyRpg.Core](src/MyRpg.Core) | The engine: characters, layers, and the sheet worked out from them. No dependencies. |
| [src/MyRpg.Rules](src/MyRpg.Rules) | Reads rule files into layers, and writes and reads a character as a file, with YamlDotNet and NCalc. |
| [rules/dnd5e](rules/dnd5e) | The one rulebook written so far: parts of D&D 5e from the SRD. Its [README](rules/dnd5e/README.md) says what it holds and what it does not model yet. |
| [rules/couriers](rules/couriers) | A second, tiny rulebook: the courier game of the wiki tutorial, with no classes, no levels and no ability modifiers. Its [README](rules/couriers/README.md) says what it holds. |
| [tests/MyRpg.Tests](tests/MyRpg.Tests) | The tests of the engine, and of the D&D rules as they ship. |

There is no application yet: the engine is used from C# and from the tests.

## Use it from C#

Reference `src/MyRpg.Rules`, which brings the engine with it.
Run from the repository folder, this works out the armor class of a first-level Monk:

```csharp
using MyRpg.Core;
using MyRpg.Rules;

var rules = Rulebook.Load("rules/dnd5e");

var monk = new Character(rules.Layer("Base"));
monk.Set("Dexterity", 16);
monk.Set("Wisdom", 14);
monk.Choose(monk.OpenChoices.Single(), rules.Layer("Monk as first class"));
monk.Add(rules.Layer("Monk 1"));

var ac = monk.Sheet["AC"];                    // 15
var steps = monk.Sheet.Explain("ArmorBase");  // Base: at least 13, Monk 1: at least 15
```

A character is kept as what the player decided, and read back with a rulebook:

```csharp
File.WriteAllText("monk.yml", CharacterFile.Write(monk));
var again = CharacterFile.Read(File.ReadAllText("monk.yml"), rules);
```

## Build and test
With the .NET 10 SDK:

```
dotnet test
```

## Documentation
- [Rule files](docs/rule-files.md): the ideas, every word a rule file can use, and the file a character is kept in.
- [D&D 5e rules](rules/dnd5e/README.md): what the one rulebook holds.
- The wiki is not published yet. Its first pages are drafted in [wiki](wiki), and the [wiki plan](docs/wiki-plan.md) says what comes next.
