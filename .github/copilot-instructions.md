# GitHub Copilot Instructions — INFOKOM Tools

## Architectural Principles

This solution is organized into four projects with strict separation of concerns:

1. **`Infokom.Tools.Domain`**
   - Houses pure domain data structures: classes, records, structs, and enums.
   - **Flat functional neutrality**: Do **not** create feature/service subfolders (such as `Generators/` or `Converters/`) in `Domain`. Domain types represent independent data entities and values regardless of how or where they are used.
   - Folder structure inside `Infokom.Tools.Domain`:
     - `Models/` — Reference `class` types representing domain entities or complex data models.
     - `Records/` — `record` / `record class` value-like data carriers (e.g., input options, parameters, configuration descriptors, or operation results).
     - `Atomics/` — `struct` types (containing primitive or unmanaged fields) and `enum` types.

2. **`Infokom.Tools.Application`**
   - Defines core service contracts and abstractions grouped by service context (e.g., `IGeneratorService`, `IConverterService`, and any future service contexts).
   - **Converter abstraction**: Models mapping from `TSource -> TTarget` (where `TSource` and `TTarget` may be identical or distinct types).
   - **Generator abstraction**: Models producing `T` from given input characteristics/options.
   - Must have zero dependencies on `Infrastructure` or UI/Client projects.

3. **`Infokom.Tools.Infrastructure`**
   - Provides concrete implementations of `Application` service interfaces (`IGeneratorService`, `IConverterService`, etc.) as well as granular, tool-specific interfaces and implementations.
   - Folder structure inside `Infokom.Tools.Infrastructure` is grouped by **core service context** (e.g., `Generators/`, `Converters/`, and future service folders), mirroring the services in `Application`.
   - Exposes a clean Dependency Injection registration extension method (e.g., `AddInfrastructure()`).

4. **`Infokom.Tool.Apps.Web.ClientApp`** (Blazor WebAssembly)
   - Preserves default application shell folders:
     - `Pages/` — Core application pages (`Home`, `NotFound`, etc.).
     - `Layout/` — Application layout components (`MainLayout`, `NavMenu`).
   - Feature routes and UI are organized at the root of `ClientApp` by **core service context** (e.g., `Generators/`, `Converters/`), with a dedicated subfolder for each specific feature/tool under its parent service folder.
   - Inside each feature subfolder:
     - `Index.razor` serves as the entry page for that route and orchestrates the view.
     - Keep `Index.razor` lean by decomposing UI responsibilities into smaller, focused sub-components within the same feature folder (e.g., separating user input controls from result rendering/preview/actions).

---

## Coding & UI Standards

- **UI Framework**: Use Microsoft Fluent UI Blazor components consistently with the existing project setup.
- **Separation of Concerns**: Never embed core generation, conversion, or business logic inside `.razor` components; delegate all operations through `Application` service interfaces.
- **Dependency Flow**:
  - `Domain` -> no project references.
  - `Application` -> references `Domain` only.
  - `Infrastructure` -> references `Application` and `Domain`.
  - `ClientApp` -> references `Application` and `Domain` (and `Infrastructure` only at composition root `Program.cs` for DI registration).
- **Autonomous Verification**: When implementing features end-to-end, ensure DI registrations, routes, and builds (`dotnet build`) succeed cleanly without warnings or errors.