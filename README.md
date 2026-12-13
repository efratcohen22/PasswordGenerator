# Password Generator

A Windows desktop app, with a Hebrew interface, that generates random passwords.

## Features

- Length from 4 to 128 characters
- Uppercase, lowercase, digits, and symbols, with at least one character from each selected type
- Option to leave out look-alike characters (`0 O o 1 l I`)
- Five passwords at once, and copy to clipboard
- A strength rating based on length, character types, and repetition

## How it works

`PasswordService` picks one character from each selected type, fills the rest from the combined set, and shuffles the result. Every random choice uses .NET's `RandomNumberGenerator`.

| File | Purpose |
|---|---|
| `PasswordService.cs` | Generation, validation, and strength rating |
| `Models.cs` | Options and strength levels |
| `Form1.cs`, `Form1.Designer.cs` | Windows Forms interface |

## Run

Requires Windows and the .NET 10 SDK.

```bash
dotnet run --project PasswordGeneratorNew.csproj
```

## Tests

```bash
dotnet test tests/PasswordGenerator.Tests.csproj
```

The tests cover length limits, required character types, look-alike filtering, and the strength rating. GitHub Actions runs them on every pull request.

## Limitations

- The strength rating is a simple heuristic, not an entropy estimate.
- The Windows Forms interface is not covered by the tests.
