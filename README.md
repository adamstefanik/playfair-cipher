![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat)
![C#](https://img.shields.io/badge/C%23-12-239120?style=flat)
![WPF](https://img.shields.io/badge/UI-WPF-0078D4?style=flat)
![xUnit](https://img.shields.io/badge/tests-xUnit-5E1F87?style=flat)

# Playfair Cipher

A Windows desktop application that encrypts and decrypts text with the Playfair cipher. Course project for Applied Cryptography (AP3KR).

## Features

**Cipher**

- 5x5 table: unique letters of the key first, then the rest of the alphabet.
- 26 letters do not fit into 25 cells: CZ merges `W` into `V`, EN merges `J` into `I`.
- Same row: shift right. Same column: shift down. Otherwise swap the columns (rectangle). Decryption shifts the other way.
- Equal letters in a pair are separated by `X` and an odd ending is completed with `X`. After the letter `X`, the filler is `Q`.

**Text filtering**

- Diacritics and special characters are removed from both the text and the key.
- Spaces become `XMEZERAX` and digits become words (`5` becomes `XPETX`). Both are restored after decryption.
- Fillers are removed after decryption.
- Known limitations: merged letters stay merged (`J` is decrypted as `I`). A real `X` or `Q` in the position of a filler is removed as a filler (`ONYX` becomes `ONY`). Text that looks like a marker is restored as a space or digit.

**User interface**

- Live table, key validation, filtered text and bigrams.
- Ciphertext in upper case, split into groups of five characters.

## Tech Stack

- **C# 12 / .NET 8** - cipher logic, no third-party packages
- **WPF** - user interface with a hand-written MVVM layer
- **xUnit** - unit and round-trip tests

## Requirements

- .NET 8 SDK (8.0.402 or a newer 8.0 release)
- Windows to run the application. Building and testing also work on macOS.

## Getting Started

1. Build the solution:
   ```bash
   dotnet build PlayfairCipher.sln
   ```
2. Run the tests:
   ```bash
   dotnet test tests/PlayfairCipher.Tests
   ```
3. Run the application (Windows only):
   ```bash
   dotnet run --project src/PlayfairCipher.Wpf
   ```

## Project Structure

```
playfair-cipher/
├── src/
│   ├── PlayfairCipher.Core/
│   │   ├── Model/        # Alphabet mode, 5x5 table
│   │   └── Services/     # Cipher, bigrams, text filter, grouping into fives
│   └── PlayfairCipher.Wpf/
│       ├── Common/       # ObservableObject, RelayCommand
│       ├── ViewModels/   # Window state and commands
│       └── Views/        # Main window
├── tests/
│   └── PlayfairCipher.Tests/
└── PlayfairCipher.sln
```

---

Made with care by <a href="https://github.com/adamstefanik">Adam Samuel Štefánik</a>.
