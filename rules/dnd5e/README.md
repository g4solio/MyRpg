# D&D 5e rules

The rule files in this folder translate parts of the System Reference Document 5.1 for MyRpg.
Feature descriptions are short summaries, not the original text.

This work includes material taken from the System Reference Document 5.1 ("SRD 5.1") by Wizards of the Coast LLC
and available at https://dnd.wizards.com/resources/systems-reference-document.
The SRD 5.1 is licensed under the Creative Commons Attribution 4.0 International License
available at https://creativecommons.org/licenses/by/4.0/legalcode.

## What is here
- `base.yml`: the values every character has (abilities, saves, skills, AC, HP), and the checks every character has to keep: no ability score above 20, no more than one first class. It asks the player for the first class of the character.
- `skills.yml`: proficiency in each skill, as layers a choice can offer. They share the group `Skill Proficiency`.
- `abilities.yml`: one point more in each ability score, as layers a choice can take more than once. They share the group `Ability Increase`.
- `classes/monk.yml`: the Monk, levels 1 to 20, and `Monk as first class`: what it gives only as the class a character starts with.
- `classes/way-of-the-open-hand.yml`: the Monk's monastic tradition. It is in the group `Monastic Tradition`, and its parts join with Monk 3, 6, 11 and 17.
- `classes/fighter.yml`: the Fighter, levels 1 to 20, and `Fighter as first class`.
- `classes/champion.yml`: the Fighter's martial archetype. It is in the group `Martial Archetype`, and its parts join with Fighter 3, 7, 10, 15 and 18.
- `fighting-styles.yml`: the six fighting styles, as layers a choice can offer. They share the group `Fighting Style`.
- `races/dwarf.yml`: the Dwarf and its subrace, the Hill Dwarf. A race is a layer like any other; it asks for its subrace with a choice.
- `equipment/armor.yml`: the twelve armors and the shield. Each is a layer the character has while it is worn; they share the group `Armor`, the shield aside.

## Not modelled yet
- Proficiencies that are not numbers: weapons, armor, tools, instruments and languages are only described in words.
- Picking the same fighting style for two choices: nothing stops the Champion from taking the style it already has.
- Fighting styles other than Defense: their bonus is on attack and damage rolls, which are not on the sheet.
- Weapons and the rest of the equipment: attack and damage rolls are not on the sheet.
- Things carried but not worn: only what is worn is a layer of the character.
- Armor without proficiency: nothing happens to who wears it. The disadvantage on Stealth of some armors is only described in words.
- Two shields: both add to the armor class. A check reports that more than one is held.
- Multiclassing: what a class gives only when it is not the first one, like its shorter list of proficiencies. The first class is the one the player picks: a check asks that it has a level, and nothing asks that the level came first.
- Rolled hit points: every level after the first uses the fixed value of the hit die.
- Remarkable Athlete on plain ability checks: the sheet has the skills and initiative, not the bare Strength, Dexterity and Constitution checks.
