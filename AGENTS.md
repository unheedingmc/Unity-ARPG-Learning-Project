# ARPG Unity Project Instructions

## Project

- Unity version: 2022.3.62f3c1
- Language: C#
- Game type: 3D ARPG
- The developer is learning Unity, so changes must remain understandable and well explained.

## Important directories

- Game code: `Assets/_Game/Scripts`
- Scenes: `Assets/_Game/Scenes`
- Prefabs: `Assets/_Game/Prefabs`
- ScriptableObject assets: `Assets/_Game/ScriptableObjects`
- Input assets: `Assets/_Game/Settings`

## Architecture

- Input collection belongs in `PlayerInput`.
- Movement logic belongs in `PlayerMovement`.
- Combat logic belongs in `PlayerCombat`.
- Skill dispatch belongs in `SkillController`.
- Character configuration uses ScriptableObject data.
- Avoid putting unrelated logic into `PlayerController`.
- Prefer component-based design over large manager classes.
- Do not introduce a new global singleton without justification.

## Unity constraints

- The project uses Unity 2022.3 LTS.
- Do not use APIs introduced only in newer Unity versions.
- Use `Rigidbody.velocity`, not `Rigidbody.linearVelocity`.
- Do not manually edit `.meta` files.
- Do not edit generated Input System C# classes directly.
- Do not modify files inside `Library`, `Temp`, `Logs`, or `Obj`.

## Coding conventions

- Classes and methods use PascalCase.
- Private fields use `_camelCase`.
- Inspector fields should normally use `[SerializeField] private`.
- Avoid public mutable fields unless required.
- Add null checks for required component and asset references.
- Keep each class focused on one responsibility.
- Do not add unnecessary abstractions for small features.

## Workflow

Before editing:

1. Inspect all relevant files.
2. Explain the proposed changes.
3. Keep the task narrowly scoped.

After editing:

1. Summarize every changed file.
2. Report any Unity Inspector setup required.
3. Check for obvious compile errors.
4. Do not claim the Unity scene was tested unless it was actually opened and tested.
5. Do not silently alter gameplay values or serialized field names.

## Definition of done

A task is complete when:

- Code is compatible with Unity 2022.3.
- Existing behavior is not unintentionally broken.
- Required Inspector setup is documented.
- The diff is small enough to review.
- Any limitations or untested behavior are clearly stated.