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
- `classes/way-of-the-open-hand.yml`: the Monk's monastic tradition. It is in the group `Monastic Tradition`, and its parts join with Monk 3, 6, 11 and 17.
- `classes/fighter.yml`: the Fighter, levels 1 to 20.
- `classes/champion.yml`: the Fighter's martial archetype. It is in the group `Martial Archetype`, and its parts join with Fighter 3, 7, 10, 15 and 18.
- `fighting-styles.yml`: the six fighting styles, as layers a choice can offer. They share the group `Fighting Style`.
- `races/dwarf.yml`: the Dwarf and its subrace, the Hill Dwarf. A race is a layer like any other; it asks for its subrace with a choice.
- `equipment/armor.yml`: the twelve armors and the shield. Each is a layer the character has while it is worn; they share the group `Armor`, the shield aside.

## Not modelled yet
- Proficiencies that are not numbers: weapons, armor, tools, instruments and languages are only described in words.
- The limit of 20 on an ability score improvement: nothing stops a pick that goes above it.
- Picking the same fighting style for two choices: nothing stops the Champion from taking the style it already has.
- Fighting styles other than Defense: their bonus is on attack and damage rolls, which are not on the sheet.
- Weapons and the rest of the equipment: attack and damage rolls are not on the sheet.
- Things carried but not worn: only what is worn is a layer of the character.
- Armor without proficiency: nothing happens to who wears it. The disadvantage on Stealth of some armors is only described in words.
- Two shields: both add to the armor class.
- Multiclassing: levels, proficiency bonus and Extra Attack are right, but a class gives its first-level hit points, saving throws and skills even when it is not the first class.
- Rolled hit points: every level after the first uses the fixed value of the hit die.
- Remarkable Athlete on plain ability checks: the sheet has the skills and initiative, not the bare Strength, Dexterity and Constitution checks.
