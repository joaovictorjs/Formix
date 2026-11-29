## Commit instructions
- Use conventional commits
- 1 logical change = 1 commit. If a commit needs an "and", then it should be 2 commits
- Don't auto-commit a change. Only run `git commit` when the user explicitly requests it in the current message
- An explicit commit request applies only to the changes requested in that same message. A "commit" request in an earlier message does NOT authorize committing later changes — wait for a new explicit request
- Don't mix style changes (formatting) with functional commits

## Dependency injection
- Register dependencies in DI as transient by default

## Views
- Always provide a parameterless constructor
- Call InitializeComponent in the constructor that receives the injected ViewModel

## Localization
- Prefer using localized strings through the designer class (`Formix.Resources.Strings` in `src/Resources/Strings.Designer.cs`) instead of hardcoded literals
- Add new keys to `src/Resources/Strings.resx`, `src/Resources/Strings.pt-BR.resx` and the matching properties to `Strings.Designer.cs`

## Testing
- Do not create automated tests or UI automation tests unless the developer requests them
