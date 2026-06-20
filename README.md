# Scrabble — Turkish Scrabble Word Game

**A C# WinForms implementation of a Turkish Scrabble-like word game with a trie-based dictionary engine and permutation-based word generation.**

![Language](https://img.shields.io/badge/language-C%23-blue)
![Platform](https://img.shields.io/badge/platform-.NET%20WinForms-green)
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio%202008-9cf)

---

## Overview

This **Turkish Scrabble** game is a university project from **April 2008** (Sakarya University, Computer Science, student: M. Emre Turhan — 051213082). It reuses the **MetSozluk trie-based dictionary engine** to validate words against a Turkish dictionary.

The player enters a set of letters, and the application:
1. Generates **all possible permutations** of those letters (including subsets via space-padding)
2. Looks up each permutation in the trie-based dictionary
3. Displays all valid Turkish words found, along with their definitions

---

## Features

- **🔤 Letter-based word formation** — type in your tiles/letters and find all valid words
- **🌳 Trie dictionary engine** — reuses the MetSozluk trie for O(k) word lookup
- **🔄 Permutation engine** — generates all possible letter combinations (including length variations)
- **📖 Dictionary definitions** — shows the meaning of each valid word found
- **🚫 Duplicate detection** — tracks already-displayed words to avoid repetition
- **🧹 Clear function** — reset the results panel

---

## How It Works

### Permutation Generation (`kombine`)

The core algorithm generates all permutations of the input letters with repetition allowed, including shorter words:

1. **Input**: A string of letters (e.g., "merhaba")
2. **Space padding**: A space character is appended to each position, allowing the permutation algorithm to generate words shorter than the full length
3. **Matrix construction**: Letters are placed into an `m × m` 2D array (where `m` = input length + 1)
4. **Pattern array**: An integer array `kalip[]` tracks which column to pick from each row
5. **Pattern incrementation**: `kalipArtir()` increments the pattern like a counter with base `m`
6. **Duplicate detection**: `kalipTest()` checks for duplicate column indexes in the current pattern (same letter can't be used twice)
7. **Star cleaning**: `yildizTemizle()` removes space characters from generated strings

### Dictionary Validation

Each generated permutation is validated against the trie:

```csharp
kelimeBul(gecici);  // Look up the generated word in the trie
```

The `kelimeBul` method:
- Calls `ara(word)` on the trie to find the word's line number
- If found, reads the definition from `sozluk.txt`
- Checks a tracking string (`liste`) to avoid displaying the same word twice
- Appends the word and its definition to the results display

### Trie Data Structure

The same trie (prefix tree) from MetSozluk is used, consisting of `harf` nodes:

| Field | Type | Purpose |
|-------|------|---------|
| `h` | `char` | The letter value |
| `yan` | `harf` | Horizontal pointer (sibling at same depth) |
| `alt` | `harf` | Vertical pointer (next letter in word) |
| `goster` | `int` | Dictionary line number (`-1` = not a word end) |

---

## Project Structure

```
MetSozlukl/
├── Form1.cs              # Main form with scrabble + trie logic (375 lines)
├── Form1.Designer.cs     # WinForms designer code
├── Form1.resx            # Form resources
├── Program.cs            # Application entry point
├── Properties/           # Assembly info
└── sozluk.txt            # Turkish dictionary file (must be in same folder)
MetSozlukl.sln            # Visual Studio solution file
```

> The solution file and project structure are shared with MetSozluk dictionary — this Scrabble variant extends the same codebase with permutation-based word discovery.

---

## Building & Running

1. **Prerequisites**: .NET Framework 2.0+, Visual Studio 2008+
2. Open `MetSozlukl.sln` in Visual Studio
3. Ensure `sozluk.txt` is in the output directory
4. Build and run (F5)
5. Enter your available letters and click the search button to find all valid words

---

## Concepts Demonstrated

| Concept | Implementation |
|---------|---------------|
| **Trie (Prefix Tree)** | Custom linked-list trie for O(k) dictionary lookup |
| **Permutation Generation** | Matrix-based combinatorial enumeration with pattern arrays |
| **Duplicate Detection** | String tracking to avoid repeated word display |
| **Subset Generation** | Space-padding technique to produce shorter words |
| **Dictionary Lookup** | Reading definitions from structured text file |
| **WinForms UI** | Text input, rich text display, button controls |

---

## License

Academic project — provided as-is for educational purposes.

*Student: M. Emre Turhan (051213082) — Sakarya University Computer Science, 2008*
