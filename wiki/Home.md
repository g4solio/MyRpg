# MyRpg

MyRpg works out a character sheet from the rules of a game and the decisions of a player.
The rules are plain YAML files that anyone can read and write. The engine that applies them is written in C#.
It began as a fork of [MyDnD](https://github.com/enrico9034/MyDnD), and it is no longer tied to one game.

## What it does

- A character is a stack of **layers**: a race, a class level, a feat, an item. Each layer says what it does to the sheet.
- The sheet is never stored. It is worked out again every time the player changes something:
  the numbers they typed in, the layers they took, the choices they made.
- Every number tells where it comes from: which layers changed it, how, and which other values they read.
- The sheet lists what the character can do in words, each with the layer that gives it.
- **Checks** say what the rules ask of a character, like "no score above 20". A check stops nothing:
  the sheet lists the checks the character does not keep, and the player and the table decide.
- A layer can ask the player to pick other layers. The engine knows which choices are still open, and what each one offers.

## What it does not do yet

- There is no application. The engine is used from C# code and from its tests.
- A character is not saved anywhere: it lives as long as the program that made it.
- It does not roll dice or follow a game in play. It works out the sheet.
- One rulebook is written: parts of D&D 5e, from the SRD.

## Where to start

- **You play or run a game**, and want to know what the engine does with the rules:
  [[How a sheet is worked out|How-a-sheet-is-worked-out]].
- **You write the rules of a game**: build a tiny one in [[Your first rule file|Your-first-rule-file]],
  then keep the [rule file reference](https://github.com/g4solio/MyRpg/blob/main/docs/rule-files.md) at hand.
- **You use the engine from C#**: [[Getting started|Getting-started]], then [[Using the engine from code|Using-the-engine-from-code]].
- **You want a large example**: the [D&D 5e rules](https://github.com/g4solio/MyRpg/tree/main/rules/dnd5e),
  and [what they hold](https://github.com/g4solio/MyRpg/blob/main/rules/dnd5e/README.md).
