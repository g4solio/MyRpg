# MyRpg

A fork of [MyDnD](https://github.com/enrico9034/MyDnD) that is no longer tied to one game.

## Did you ever thought "that so much time wasted arraging my character sheet ?"
Whatever it was DnD or another RP game that shouldn't be the case.
We think that you should spend time opn things that matter and not checking if any rule event the most obscure are followed.

## The Goal
That's why we are developing MyRpg, this tool does all the heavy lifting duiring your character sheet creation/update.
Once all the rule of your preferred RPG are loaded into the system ( it will be very easy, they are plain YAML files ),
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
  Athletics: { add: 1, if: Level >= 5 }
```

The sheet is worked out again from the layers every time something changes,
and every number can tell where it comes from.

A layer can also list features in words, say what it asks of the character with checks,
ask the player to pick other layers, and a class is written level by level.
[Rule files](docs/rule-files.md) describes the idea and everything a rule file can say.

The rules written so far are in [rules](rules): the D&D 5e base values, the skills and the Monk.

## Build and test

```
dotnet test
```

# WIKI IS UNDER CONSTRUCTION
