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

Besides `add` there is `at_least`, for a value that is never lower than something,
and any line can have an `if`:

```yaml
name: Belt of Giant Strength
sheet:
  Strength: { at_least: 21 }
  Athletics: { add: 1, if: Level >= 5 }
```

A class is written level by level, and every level becomes a layer of its own, like "Monk 2".
Each level counts for `Level` and for the level of its class, here `MonkLevel`.
`features` lists what the character can now do, in words:

```yaml
name: Monk
levels:
  2:
    sheet:
      KiPoints: MonkLevel
    features:
      Flurry of Blows: After the Attack action, spend 1 ki point to make two unarmed strikes.
```

A layer can ask the player to pick other layers, with `choose`:

```yaml
name: Monk
levels:
  1:
    choose:
      Skills:
        pick: 2
        from: [Acrobatics Proficiency, History Proficiency, Stealth Proficiency]
```

A name in `from` is a layer, or a whole group of layers. A layer says which group it is in,
so `from: Skill Proficiency` offers every skill without listing them:

```yaml
name: Acrobatics Proficiency
group: Skill Proficiency
sheet:
  AcrobaticsProficiency: { at_least: 1 }
```

The sheet is worked out again from the layers every time something changes,
and every number can tell where it comes from.

The rules written so far are in [rules](rules): the D&D 5e base values, the skills and the Monk.

## Build and test

```
dotnet test
```

# WIKI IS UNDER CONSTRUCTION
