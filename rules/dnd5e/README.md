# D&D 5e rules

The rule files in this folder translate parts of the System Reference Document 5.1 for MyRpg.
Feature descriptions are short summaries, not the original text.

This work includes material taken from the System Reference Document 5.1 ("SRD 5.1") by Wizards of the Coast LLC
and available at https://dnd.wizards.com/resources/systems-reference-document.
The SRD 5.1 is licensed under the Creative Commons Attribution 4.0 International License
available at https://creativecommons.org/licenses/by/4.0/legalcode.

## What is here
- `base.yml`: the values every character has (abilities, saves, skills, AC, HP).
- `skills.yml`: proficiency in each skill, as layers a choice can offer. They share the group `Skill Proficiency`.
- `abilities.yml`: one point more in each ability score, as layers a choice can take more than once. They share the group `Ability Increase`.
- `classes/monk.yml`: the Monk, levels 1 to 20.

## Not modelled yet
- Some choices: the Monk's skills and ability score improvements are a `choose`, but the tool and the monastic tradition are still described in words; the player enters the result by hand.
- The limit of 20 on an ability score improvement: nothing stops a pick that goes above it.
- Equipment: armor and shield are two flags the player enters, `WearingArmor` and `WieldingShield`.
- Multiclassing: a class gives its first-level hit points and saving throws even when it is not the first class.
- Races, so `Speed` starts at 0.
- Rolled hit points: every level after the first uses the fixed value of the hit die.
