# AGENTS.md

This repository is a small C# console sample that models an educational system with object-oriented relationships.

## Project shape
- Entry point: [Program.cs](Program.cs)
- Primary namespace: `ProyectoConsolaObjetos1`
- Main model folders:
  - [Models/Base](Models/Base)
  - [Models/Users](Models/Users)
  - [Models/Academic](Models/Academic)
  - [Models/Details](Models/Details)

## Working conventions
- Prefer the source files in the workspace over the older diagrams in [README.md](README.md).
- The current implementation centers on the following real types:
  - `Usuario` as the abstract-style base account/user model in [Models/Base/Usuario.cs](Models/Base/Usuario.cs)
  - `Cliente` and `Empleado` in [Models/Users](Models/Users)
  - `Career` and `Clases` in [Models/Academic](Models/Academic)
  - `AcademicRecord` and `CareerRequirement` in [Models/Details](Models/Details)
- Keep changes aligned with the project’s OOP pattern: inheritance from `Usuario`, composition in `Career`/`AcademicRecord`, and aggregation in `Career`/`Clases`.

## Build and run
Use the repo’s standard .NET commands from the project root:
- `dotnet build`
- `dotnet run`

## Important notes for AI agents
- The README diagram is documentation-oriented and contains older names such as `Person`, `Student`, `Teacher`, and `AdminUser`; the source currently uses `Usuario`, `Cliente`, and `Empleado`.
- When editing or searching, rely on the actual C# sources in the workspace rather than the older naming in the documentation.
- The project targets `.NET 10` in [proyecto_consola_objetos_1.csproj](proyecto_consola_objetos_1.csproj), so keep changes compatible with that target.

## Useful references
- [README.md](README.md) for the domain overview and the conceptual OOP narrative.
- [Program.cs](Program.cs) for the demonstration flow that exercises the models.
