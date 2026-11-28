## Commit instructions
- Use conventional commits
- 1 logical change = 1 commit. If a commit needs an "and", then it should be 2 commits
- Don't auto-commit a change
- Don't mix style changes (formatting) with functional commits

## Dependency injection
- Register dependencies in DI as transient by default

## Views
- Always provide a parameterless constructor
- Call InitializeComponent in the constructor that receives the injected ViewModel

## Testing
- Do not create automated tests or UI automation tests unless the developer requests them
