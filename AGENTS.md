# Repository Guidelines

Everything below is mandatory; if any instruction conflicts with agent defaults, these instructions take precedence.

## Project Structure & Module Organization

The solution entry point is `*.sln` or `*.slnx` in the repository root. Organize production code in non-test project directories (for example API hosts, application services, and domain libraries). Keep automated tests in dedicated test projects, with separate unit-test (_.Tests) and integration-test (_.IntegrationTests) projects where applicable. Treat `bin/` and `obj/` as generated output; do not edit or commit changes there intentionally.

## Dotnet Restore Policy

Assume this Codex environment has restricted network access.

- Run `dotnet restore` separately when package restore is needed.
- Run `dotnet restore` outside the sandbox, and prompt the user for approval before requesting escalation for it.
- Prompt the user before modifying project or package references, including changes to `.csproj` `ProjectReference` or `PackageReference` items.
- After a successful restore, use `--no-restore` for subsequent `dotnet` commands such as `build`, `test`, `run`, `publish`, and `pack`.
- Re-run `dotnet restore` whenever restore inputs change (project/package references, project graph, or solution composition).

## Build, Test, and Development Commands

Do not use the solution file in commands, just run commands from root, or add specific project if you want to narrow a command scope:

```powershell
dotnet restore
dotnet build --no-restore
dotnet test --no-restore --no-build
```

```powershell
dotnet build <specific-project>  --no-restore
dotnet test <specific-project> --no-restore --no-build
```

`restore` resolves NuGet packages, `build` compiles all projects, `test` runs both xUnit v3 test suites, and `run` starts the API locally. Prefer `Debug` for day-to-day work unless a release build is required. In this Codex environment, run `dotnet restore` outside the sandbox when package restore is needed, then use `--no-restore` for subsequent `dotnet` commands. Do not parallelize dependent `dotnet` steps. If `test --no-build` depends on a fresh build output, run the build first and only start tests after the build succeeds.

## Coding Style & Naming Conventions

Follow repository formatting and style rules from `.editorconfig`. Keep types and public members in `PascalCase`, local variables and parameters in `camelCase`, and name test methods to describe behavior, for example `CreateOrder_RejectsEmptyItems`. Favor explicit, readable code over compact shortcuts, especially in domain logic. After code changes, run `dotnet format` you have to run it outside of sandbox.

## Testing Guidelines

Both test projects use xUnit v3 and the Microsoft Testing Platform runner; integration tests also use `Microsoft.AspNetCore.Mvc.Testing`. Add unit tests for domain rules and integration tests for HTTP behavior when endpoints change. Keep tests deterministic and focused on one behavior. After a successful restore and build, run `dotnet test --no-restore --no-build` before submitting changes. When changes are limited to application code and do not alter project references or shared domain behavior, prefer building and testing only the relevant downstream test projects instead of the entire solution.

## Commit & Pull Request Guidelines

Git history is not available in this workspace snapshot, so use short, imperative commit subjects such as `Add order validation tests`. Keep commits scoped to one change. Pull requests should summarize the behavior change, list verification steps, link any related issue, and include request/response examples when API behavior changes.

## Configuration & Contributor Notes

The projects target `net10.0` (`global.json` is present), so use the SDK already configured for the repository. Do not introduce custom SDK install paths or suppress warnings without a concrete reason. Prompt the user before modifying project files in ways that change project references or package references. If local `dotnet` commands fail because of environment or access restrictions, document that in the PR handoff.

## .NET API Usage Guidance

Before implementing or changing usage of ASP.NET Core/.NET APIs, verify the recommended approach in official Microsoft documentation first. Do not freestyle framework patterns when guidance exists (for example, validation, endpoint wiring, result types, hosting, DI, or middleware behavior).

## API Contract Metadata Convention

For validated endpoints, always declare validation error responses in OpenAPI metadata so clients can discover them from the contract. At minimum, include `400` as `ValidationProblemDetails` (`application/problem+json`) using endpoint metadata conventions/extensions rather than ad-hoc omissions.

## Command Execution

When running shell commands, execute the requested command directly. Do not wrap commands in an extra shell such as `pwsh -Command`, `powershell -Command`, `cmd /c`, or `bash -lc` unless the user explicitly asks for that wrapper or the command cannot be expressed otherwise.

For approval `prefix_rule` values, use the semantic command tokens, not the shell wrapper. For example, use `["dotnet", "test"]`, not `["pwsh", "-Command", "dotnet test"]` or `["C:\\Program Files\\PowerShell\\7\\pwsh.exe", "-Command", "dotnet test"]`.

## Impact-Based Test Workflow (Codex)

When choosing build/test scope, always use graph-driven impact analysis instead of manual `.csproj` scanning:

1. Ensure restore graph exists and is current:
    - `dotnet msbuild /t:GenerateRestoreGraphFile -maxcpucount:1 /p:RestoreGraphOutputPath=restoregraph.json`
    - Regenerate `restoregraph.json` whenever restore inputs change, including:
        - any `*.csproj`
        - `Directory.Build.props` or `Directory.Build.targets`
        - `global.json`
        - `nuget.config` / `NuGet.Config`
        - solution file changes (`*.sln`, `*.slnx`)
2. Determine changed projects from git status:
    - `./scripts/impacted-tests-from-git-status.ps1`
3. Use returned impacted test projects as the default/narrow test scope.
4. Build each impacted test project before testing it:
    - `dotnet build <ImpactedTestProject.csproj> --no-restore`
    - `dotnet test <ImpactedTestProject.csproj> --no-restore --no-build`

Use `./scripts/impacted-tests-from-graph.ps1 <changed-project.csproj>...` when changed projects are already known explicitly.
