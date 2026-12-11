# Rule files

The rules of a game are plain YAML files. This page describes the idea behind them and everything they can say.

## The idea

A character keeps only what the player decided: the numbers they typed in, the layers they took
and the choices they made. A **layer** is anything a character can have: a race, a class level, a feat, an item.
Each layer says what it does to the sheet. A layer can be taken off again: an armor is a layer only while it is worn.

The **sheet** is never stored. Every time something changes it is worked out again from the layers:

```
  what the player decided                              what is worked out
  -----------------------                              ------------------

  Base                 where every value starts
  Player               the numbers typed in
  Dwarf               \
  Monk 1               |  the layers, in the order
    Stealth Proficiency|  the character got them   ==>  Sheet
  Monk 2              /                                 AC 15, HP 17, Stealth 5 ...
                                                        each with the steps that made it
```

The rules of all the layers are applied again and again, until a pass changes nothing.
So a rule can read any value of the sheet, whichever layer changes it and wherever that layer sits in the stack:
the Monk's armor follows Wisdom even when an item raises Wisdom later.

Because the sheet is built from steps, every number can tell where it comes from:
`Base: 10`, `Monk 1: at least 15`.

## A layer

```yaml
name: Dwarf
sheet:
  Constitution: { add: 2 }
  Speed: { add: 25 }
```

| Key | What it holds |
|---|---|
| `name` | The name of the layer. No two layers of a rulebook share a name. |
| `sheet` | What the layer does to the values of the sheet. |
| `features` | What the layer lets the character do, in words. |
| `checks` | What the layer asks of the character. |
| `choose` | What the layer asks the player to pick. |
| `groups` | The groups the layer is in, so a choice can offer it. |
| `stacks` | `true` when one choice can pick the layer more than once. |
| `with` | Parts of the layer that wait for another layer. |
| `levels` | Only for a class, in place of everything but `name`. |

## Values

Each line under `sheet` is the name of a value and what to do to it.
A name is one word, without spaces or dots: `SleightOfHand`, not `Sleight of Hand`.

A bare formula is short for `add`, and it is how the base layer says where a value starts:

```yaml
name: Base
sheet:
  Constitution: 0
  ConstitutionMod: floor((Constitution - 10) / 2)
  HP: ConstitutionMod * Level
```

A formula can use numbers, the names of other values, `+ - * /`, brackets,
and functions like `floor`, `min` and `max`.

Every value must start somewhere. A rule that reads a value no layer gives is an error,
so a typo in a name is found at once.

A rule must not add a value to itself, like `HP: { add: HP }`: the sheet would never stop changing.
The engine gives up after 20 passes and names the values that keep moving.

## Operations

| Operation | What it does |
|---|---|
| `add` | Adds the amount. |
| `at_least` | Raises the value to the amount, if it is lower. |
| `at_most` | Lowers the value to the amount, if it is higher. |

```yaml
name: Belt of Giant Strength
sheet:
  Strength: { at_least: 21 }
---
name: Improved Critical
sheet:
  CriticalOn: { at_most: 19 }
```

The operations are applied in the order of the table, whatever the order of the layers:
first everything that adds, then `at_least`, then `at_most`. A line has exactly one operation.

```
  Strength   15 --add 2--> 17 --at_least 21--> 21 --at_most 20--> 20
```

A formula with a comma, like `min(DexterityMod, 2)`, cannot go inside `{ }`, where a comma starts the next key.
Write the line in its long form:

```yaml
sheet:
  ArmorBase:
    at_least: 12 + min(DexterityMod, 2)
```

## Conditions

Any line can have an `if`. The line counts only while the formula is true:

```yaml
sheet:
  Speed:
    add: UnarmoredMovement
    if: WearingArmor == 0 and WieldingShield == 0
```

A condition can compare with `== != < <= > >=` and join with `and`, `or`, `not`.

## Replacing a formula

Some things do not add to a number: they are another way to work it out. An armor replaces `10 + Dexterity`.
There is no operation for that. Give the number a value of its own, and let every way to work it out
raise that value with `at_least`. A way that does not always apply says when, with an `if`.
The best one that applies wins.

```yaml
name: Base
sheet:
  WearingArmor: 0
  ArmorBase: { at_least: 10 + DexterityMod, if: WearingArmor == 0 }
  AC: ArmorBase
---
name: Chain Mail
sheet:
  WearingArmor: { at_least: 1 }
  ArmorBase: { at_least: 16 }
---
name: Shield
sheet:
  AC: { add: 2 }
```

```
                         ArmorBase
  Base         at_least  10 + Dexterity             while no armor is worn
  Monk 1       at_least  10 + Dexterity + Wisdom    while no armor is worn and no shield is held
  Chain Mail   at_least  16
                         ---------------------
                         the best that applies  ==>  AC, and a shield adds 2 on top
```

So ring mail is 14 even for a character who would have 15 without it,
and two armors worn by mistake count as the better one: they do not add up.

## Features

What the character can do that is not a number, as `Name: description`.
The sheet lists them with the layer that gave each one.

```yaml
features:
  Flurry of Blows: After the Attack action, spend 1 ki point to make two unarmed strikes.
```

Put the description in quotes when it holds a colon followed by a space.

## Checks

What the rules ask of a character, as `Name: formula`. The formula must be true.

```yaml
name: Base
checks:
  Strength is at most 20: Strength <= 20
```

A check stops nothing. The player can still type the number or take the layer, and the sheet is worked out
all the same. It lists the checks that do not hold, each with the layer that asks it:

```
  Player   Strength 22
  Base     asks "Strength is at most 20"   ==>   Sheet
                                                 Strength 22
                                                 failed checks:
                                                   Base: Strength is at most 20
```

The checks of a layer are the collection a character with that layer has to keep.
Those of the base layer hold for every character. A layer asks its own only while it is on the character,
so what is about one class sits in that class:

```yaml
name: Monk
levels:
  1:
    sheet:
      Classes: 1
    checks:
      Monk with another class needs Dexterity 13 and Wisdom 13:
        Classes <= 1 or (Dexterity >= 13 and Wisdom >= 13)
```

A layer can hold nothing but checks. That is how a table says the rules it plays by:
a game where a character has one class adds this layer to its characters, or writes the check in its base layer.

```yaml
name: One Class Only
checks:
  One class only: Classes <= 1
```

- A check reads the finished sheet and changes none of its numbers.
- A check that reads a value no layer gives is an error, like any other formula.
- A layer that is on the character twice asks its checks once.
- `Classes` is a value like any other, not a word of the engine: in the D&D rules each class adds 1 to it at its first level.

## Choices

A layer can ask the player to pick other layers. An option is just the name of a layer,
so choosing means "add one of these layers to the character".

```yaml
name: Monk
levels:
  1:
    choose:
      Skills:
        pick: 2
        from: [Acrobatics Proficiency, History Proficiency, Stealth Proficiency]
```

| Key | What it holds |
|---|---|
| `pick` | How many layers to pick. Always written, even when it is 1. |
| `from` | What is on offer: one name or a list of names. |

A name in `from` is a layer, or a whole group of layers:

```
  Monk 1
    |
    +-- choose "Skills", pick 2, from:
          |
          +-- "Stealth Proficiency"  -->  the layer with that name
          +-- "Skill Proficiency"    -->  every layer in that group
```

A layer joins a group with `groups`, which takes one name or a list:

```yaml
name: Acrobatics Proficiency
groups: Skill Proficiency
sheet:
  AcrobaticsProficiency: { at_least: 1 }
```

```yaml
name: Fire Bolt
groups: [Wizard Spell, Sorcerer Spell]
```

So `from: Skill Proficiency` offers every skill without listing them, and a new layer joins every choice
that names its group, without touching the layers that ask.

The picked layers join the character right after the layer that asked.
In the steps of a value a picked layer is shown with the layer that asked for it: `Monk 4: Dexterity +1`.
A picked layer can ask a choice of its own, like a feat that grants a skill.

The player must pick exactly as many layers as asked, all on offer, and each only once unless it stacks (see below).
A name in `from` that is no layer and no group is an error when the rules are read.

### Picking the same layer more than once

Some options can be taken more than once: twice, or as many times as the choice has picks.
The option says so itself, with `stacks`:

```yaml
name: Strength +1
groups: Ability Increase
stacks: true
sheet:
  Strength: { add: 1 }
```

The choice stays as it is. With six such layers, one per ability, this is an ability score improvement:
+2 to one ability is the same layer twice, +1 to two abilities is two layers.

```yaml
choose:
  Ability Score Improvement:
    pick: 2
    from: Ability Increase
```

A pick may not lead back to the layer that asked for it, directly or through the layers it picked.

## Parts that wait for another layer

A layer can keep some of what it gives for later. Under `with`, each part names the layer it waits for
and joins the character once that layer is on it:

```yaml
name: Way of the Open Hand
groups: Monastic Tradition
with:
  Monk 3:
    features:
      Open Hand Technique: After a Flurry of Blows hit you can knock the target prone, push it or stop its reactions.
  Monk 6:
    sheet:
      WholenessOfBodyHealing: 3 * MonkLevel
    features:
      Wholeness of Body: As an action, regain hit points equal to three times your monk level.
```

```
  Monk 3  -- asks "Monastic Tradition" -->  Way of the Open Hand
                                              |
  Monk 3  is on the character  ------------>  +-- with Monk 3   joins
  Monk 6  is on the character  ------------>  +-- with Monk 6   joins
  Monk 11 is not there yet                    +-- with Monk 11  waits
```

This is how a subclass is written: the Monk asks for its tradition once, at level 3,
and the tradition grows as the Monk gains levels.

- A part holds `sheet`, `features`, `checks` and `choose`, like a level of a class.
- A part joins right after the layer it waits for, and shows in the steps of a value as `Way of the Open Hand with Monk 6`.
- A part waits for a layer, not for a number. "From character level 5" is still an `if` on a line of the sheet.
- A part waits for a layer the player added or picked. It does not wait for another part.
- A part that names no layer is an error when the rules are read.

## Classes

A class is written level by level. Every level becomes a layer of its own, named after the class: "Monk 2".

```yaml
name: Monk
levels:
  1:
    sheet:
      HP: 5 * MonkLevel
  2:
    sheet:
      KiPoints: MonkLevel
    features:
      Ki: You have as many ki points as monk levels.
  3:
```

- A level holds `sheet`, `features`, `checks` and `choose`. Nothing else goes next to `levels` but `name`.
- Each level adds 1 to `Level`, and 1 to the level of its class: `MonkLevel` for "Monk".
  That is why `KiPoints: MonkLevel` stays right for a character with levels in two classes.
- A level that is empty, or that the file skips, is still a level.

### What only the first class gives

In some games the class a character starts with gives more than a class it takes later:
the whole hit die at first level, the saving throws, the skills.
A rule file has no word for that. It is a layer of its own, and the base layer asks the player for it:

```yaml
name: Base
choose:
  First Class:
    pick: 1
    from: First Class
---
name: Monk as first class
groups: First Class
sheet:
  # The whole d8 at first level, in place of the 5 of any other level.
  HP: 3
  DexteritySaveProficiency: { at_least: 1 }
  # Starts here too, so the check can read it on a character with no Monk level.
  MonkLevel: 0
checks:
  The character has a Monk level: MonkLevel >= 1
choose:
  Skills:
    pick: 2
    from: [Acrobatics Proficiency, Stealth Proficiency]
---
name: Monk
levels:
  1:
    sheet:
      HP: 5 * MonkLevel
```

```
  the player decided              what joins

  First Class: Monk     ------>   Monk as first class      HP 3, the saves, the skills
  Monk 1                ------>   Monk 1                   HP 5
  Monk 2                ------>   Monk 2
  Fighter 1             ------>   Fighter 1                HP 6
                                  (Fighter as first class was not picked)
```

- The first class is what the player says it is. The engine does not work it out from the order of the levels.
- The check tells when the picked class has no level on the character.
- The choice picks one first class. A layer can also be added to a character without being picked,
  so the D&D rules count the first classes in a value and check that there is no more than one.
- In the steps of a value the layer shows with the layer that asked for it: `Base: Monk as first class`.
- A game where a character has one class needs none of this: everything goes in level 1.

## Files

- A rulebook is a folder. Every `.yml` file in it is read, subfolders included.
- A file can hold several layers, separated by a line with `---`.
- A layer can name layers of any other file.
- A mistake is reported with its file and line: `classes/monk.yml, line 12: unknown key 'ad'; expected one of: add, at_least, at_most, if.`

## Using the rules from code

```csharp
var rules = Rulebook.Load("rules/dnd5e");

var monk = new Character(rules.Layer("Base"));
monk.Set("Dexterity", 16);
monk.Add(rules.Layer("Monk 1"));

var firstClass = monk.OpenChoices.Single();  // the base layer asks for it
monk.Choose(firstClass, rules.Layer("Monk as first class"));

var skills = monk.OpenChoices.Single();      // and the first class asks for its skills
monk.Choose(skills, rules.Layer("Acrobatics Proficiency"), rules.Layer("Stealth Proficiency"));

monk.Add(rules.Layer("Leather Armor"));     // an item is a layer too
monk.Remove(rules.Layer("Leather Armor"));  // and can be taken off again

monk.Sheet["Acrobatics"];          // 5
monk.Sheet.Explain("Acrobatics");  // the steps that made it
monk.Sheet.Features;               // what the character can do
monk.Sheet.FailedChecks;           // what the rules ask and the character does not keep
rules.Options(skills);             // the layers a choice offers
```
